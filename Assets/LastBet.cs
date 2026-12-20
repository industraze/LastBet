using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using static UnityEngine.Mathf;
using R = UnityEngine.Random;

public partial class LastBet : MonoBehaviour
{
    enum Phase { Title, Draft, Bet, Moving, Review, Score, Round, End }
    Phase phase;
    int stage, lives, turn, player, house, dealer, bet, extra, selected, modifier, dead, result, target, award, profit;
    bool endless, paused, rules, before, after, won;
    bool Duel => turn==6;
    readonly List<int> bag=new(), offers=new(), clues=new();
    readonly HashSet<int> spent=new();
    string voice="", status="";
    readonly string[] names={"Проклятый магнит","Сломанный секундомер","Глаз шулера","Поддельная фишка","Просроченный чек"};
    readonly string[] effects={"Выберите число. Шарик с соседнего сектора притянется к нему.","После хода: повторить вращение. Новый исход обязателен.","Увидеть четыре сектора. Один из них выпадет.","Выберите дополнительную ставку на пару или цвет. Платит лучшая.","После хода: убрать до двух очков дилера."};
    readonly string[] openings={"Пять печатей. Три жизни. Подпись уже стоит. Ваша, полагаю?","Не оборачивайтесь. Ушедшие не любят, когда их считают.","Вы заметили трещину? Я тоже. Вчера её не было.","Кто-то просил выключить свет. Кажется, это были вы.","Наконец-то можно снять лицо."};
    readonly string[] closing={"Первый замок щёлкнул. Вы ведь слышали?","Ещё один стол опустел. Какая жалость.","Третья печать. Вы начинаете мне дорого обходиться.","Одна осталась. Давайте без свидетелей.","Дверь открыта. Уходите, пока я помню договор."};
    readonly string[] threats={"Ваш ход.","Дом забирает свою долю.","Один номер сегодня мёртв.","Числа больше не принимаю.","После вас. Настаиваю.","В темноте руки на стол."};
    readonly string[] mods={"","Налог: −1 к выигрышу, минимум 1","Мёртвый сектор: ","Точные ставки закрыты","Слепая ставка: вы ходите первым","Сбой питания: предметы отключены"};
    readonly string[] chatter={"Дышите тише. Я слушаю шарик.","Золото здесь ничего не весит. А вот секунда…","Пятый ряд, у колонны. Я когда-то сидел там.","Не торопитесь. Часы встали ещё до вашего прихода.","На что поставите, если завтра всё-таки наступит?"};
    int Form => Min(stage,5)-1;
    static int Number(int slot)=>slot==6?11:slot>6?slot-1:slot;
    static int Slot(int n)=>n==11?6:n>5?n+1:n;
    static string Num(int n)=>n==11?"00":n.ToString();
    static string NameOf(int b)=>b<0?"—":b==0?"Красное":b==1?"Чёрное":b<7?$"{2*b-3}–{2*b-2}":(b-6).ToString();
    bool Curse(int n)=>!Duel&&(n==0||n==11||n==dead);
    int Points(int b,int n)
    {
        if(b<0||Curse(n))return 0;
        if(b<2)return n%2==1-b?2:0;
        if(b<7)return (n-1)/2==b-2?5:0;
        return b-6==n?9:0;
    }
    int DealerBet()
    {
        int gap=player-house;
        int choice;
        do {
            choice=stage>=3 && gap>=5 && turn>=4 ? R.Range(7,17):
                stage>=2 && R.value<(stage>=3&&gap>1?.72f:.34f)?R.Range(2,7):R.Range(0,2);
        } while(choice==bet||choice==extra||(choice>=7&&choice-6==dead));
        return choice;
    }
    void NewGame(bool infinite)
    {
        endless=infinite; stage=1; lives=3; bag.Clear(); ResetRoom(); Draft();
    }
    void Draft()
    {
        phase=Phase.Draft;turn=player=house=0;
        coin.gameObject.SetActive(false);bonus.gameObject.SetActive(false);
        selected=-1; voice=endless?"Договор продлён. У этой ночи нет последнего часа.":openings[Form]; status="";
        offers.Clear(); spent.Clear();
        offers.AddRange(Enumerable.Range(0,5).Except(bag).OrderBy(_=>R.value).Take(bag.Count==0?3:2));
    }
    void BeginRound(int item=-1,int index=-1)
    {
        if(index>=0) bag[index]=item;
        else if(item>=0) bag.Add(item);
        player=house=turn=0; Next();
    }
    void Next()
    {
        turn++; before=after=false; clues.Clear();
        bet=dealer=extra=target=selected=dead=result=-1; modifier=0;
        if(!Duel&&(stage==2&&turn==3||stage==3&&turn%2==0||stage==4&&turn%2==1||stage==5&&turn>1||stage>5))
            modifier=R.Range(1,6);
        if(modifier==2)dead=R.Range(1,11);
        if(Duel) { dealer=R.Range(0,2); bet=1-dealer; }
        else if(modifier!=4)dealer=DealerBet();
        status=Duel?"Последняя ставка   /   только противоположные цвета":mods[modifier]+(dead>0?Num(dead):"");
        voice=Duel?"Равный счёт. Один оборот. Без фокусов.":modifier!=0?threats[modifier]:turn==1?openings[Form]:chatter[R.Range(0,5)];
        if(modifier!=0)Sound(870,.22f);
        phase=Phase.Bet; Mark();
    }
    bool Usable(int i)=>!Duel&&modifier!=5&&!spent.Contains(i)&&
        (phase==Phase.Bet?!before&&i!=1&&i!=4:phase==Phase.Review&&!after&&(i==1||i==4&&profit>0));
    void Use(int i)
    {
        if(!Usable(i))return;
        if(i==0||i==3){selected=selected==i?-1:i;return;}
        StartCoroutine(Activate(i));
    }
    IEnumerator Activate(int i)
    {
        selected=-1; spent.Add(i);
        bool post=phase==Phase.Review;
        phase=Phase.Moving;
        if(post)after=true; else before=true;
        yield return Gesture(i);
        if(i==1){yield return Spin(true);yield break;}
        if(i==2) clues.AddRange(Enumerable.Range(0,12).OrderBy(_=>R.value).Take(4));
        if(i==4)profit=Max(0,profit-2);
        voice=new[]{"Думаете, железо вас послушает?","Ещё раз.","Подглядывать нехорошо.","Я чеканил другие фишки.","Просрочен… Ладно. Из уважения к подписи."}[i];
        phase=post?Phase.Review:Phase.Bet; Mark();
    }
    bool Legal(int b)=>phase==Phase.Bet && !Duel && (selected==0?b>=7&&b-6!=dead:
        b!=dealer&&b!=extra&&(b<7||modifier!=3&&b-6!=dead)&&(selected!=3||b<7&&b!=bet));
    void Pick(int b)
    {
        if(!Legal(b))return;
        Sound(460,.09f);
        if(selected==0){target=b-6;StartCoroutine(Activate(0));}
        else if(selected==3){extra=b;StartCoroutine(Activate(3));}
        else {bet=b;Mark();}
    }
    IEnumerator Spin(bool repeat=false)
    {
        phase=Phase.Moving;
        if(dealer<0)dealer=DealerBet();
        voice=repeat?"Время в долг. Проценты потом.":"Ставки сделаны. Руки прочь.";
        int raw=Duel?R.Range(1,11):clues.Count>0&&!repeat?clues[R.Range(0,4)]:R.Range(0,12);
        int diff=Abs(Slot(raw)-Slot(target));
        result=target>0&&(diff==1||diff==11)?target:raw;
        yield return Roll(raw,result);
        award=Max(Points(bet,result),Points(extra,result));
        if(modifier==1&&award>1)award--;
        profit=Curse(result)?1:Points(dealer,result);
        voice=Curse(result)?"Дом всегда узнаёт своих.":award>profit?"Хороший ход. Почти честный.":profit>award?"Запишем на ваш счёт. В графу долгов.":"Мы оба слышим один и тот же смех?";
        phase=Phase.Review;
        if(after||Duel) Settle();
    }
    void Settle()
    {
        player+=award; house+=profit;
        phase=Phase.Score;
        Sound(award>profit?630:119,.45f);
    }
    void Advance()
    {
        if(turn<5||player==house){Next();return;}
        won=player>house;
        if(!won)lives--;
        phase=Phase.Round;
        voice=won?(endless&&stage>=5?"Красивая победа. А теперь посмотрите на часы.":closing[Form]):lives>0?"Одно биение за один долг. Сыграем ещё?":"Теперь вы будете сидеть у колонны.";
        if(lives==0||won&&stage==5&&!endless){
            phase=Phase.End;
            if(won){PlayerPrefs.SetInt("free",1);PlayerPrefs.Save();StartCoroutine(Exit());}
        }
    }
    IEnumerator Continue()
    {
        phase=Phase.Moving;
        if(won){stage++;if(stage<=5)yield return Darken();}
        Draft();
    }
}
