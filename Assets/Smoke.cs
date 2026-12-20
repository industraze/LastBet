#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Linq;
using UnityEditor;

public partial class LastBet
{
    [RuntimeInitializeOnLoadMethod]
    static void CheckTable()
    {
        if(Application.isBatchMode&&System.Environment.GetCommandLineArgs().Contains("TableCheck.Run"))
            Object.FindFirstObjectByType<LastBet>().StartCoroutine(Check());
    }
    static IEnumerator Check()
    {
        yield return null;
        var table=Object.FindFirstObjectByType<LastBet>();
        table.StartCoroutine(table.Trial());
        yield return new WaitForSecondsRealtime(50);
        Debug.LogError("Trial timed out");
        EditorApplication.Exit(1);
    }
    void Require(bool pass,string condition)
    {
        if(!pass){Debug.LogError(condition);EditorApplication.Exit(1);}
    }
    IEnumerator Trial()
    {
        Time.timeScale=14;
        NewGame(false);
        Require(offers.Distinct().Count()==3,"draft");
        BeginRound(2);
        Use(2);
        while(phase==Phase.Moving)yield return null;
        Require(clues.Count==4,"eye");
        Pick(1-dealer);
        yield return Spin();
        Require(clues.Contains(result),"eye prediction");
        Settle();
        Advance();
        bag.Add(0);bag.Add(1);
        selected=0;Pick(12);
        while(phase==Phase.Moving)yield return null;
        Require(target==6,"magnet");
        Pick(12);yield return Spin();
        Use(1);while(phase==Phase.Moving)yield return null;
        Require(phase==Phase.Score,"watch");
        turn=5;player=house=3;Advance();
        Require(Duel&&bet!=dealer,"tie");
        yield return Spin();
        Require(player!=house&&result>=1&&result<=10,"tie resolved");
        for(int i=1;i<=5;i++){
            Require(stage==i&&guests.Count(g=>g.gameObject.activeSelf)==(5-i)*12,"hall");
            if(i==5)break;
            turn=5;player=12;house=0;Advance();yield return Continue();
            Require(offers.Count==2&&!offers.Intersect(bag).Any(),"replacement");
            BeginRound();
        }
        Require(lights.All(l=>l.intensity==0),"lights");
        for(int i=0;i<3;i++){
            turn=5;player=0;house=8;Advance();
            if(i<2){yield return Continue();BeginRound();}
        }
        Require(phase==Phase.End&&lives==0,"defeat");
        NewGame(false);BeginRound(3);selected=3;Pick(2);
        while(phase==Phase.Moving)yield return null;
        Require(extra==2,"chip");
        bag.Add(4);profit=5;phase=Phase.Review;Use(4);
        while(phase==Phase.Moving)yield return null;
        Require(profit==3,"cheque");
        Debug.Log("TABLE CHECK PASSED");
        EditorApplication.Exit(0);
    }
}
#endif
