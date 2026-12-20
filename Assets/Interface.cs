using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;

public partial class LastBet
{
    float width, height, mid;
    GUIStyle text;
    bool Ready=>bet>=0&&selected<0;
    static Color Hue(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
    void Box(float x,float y,float w,float h,string tint="100C0BF0")
    {
        GUI.color=Hue(tint);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Label(float x,float y,float w,float h,string line,int size=20,string tint="F3E2C3")
    {
        text.fontSize=size;text.normal.textColor=Hue(tint);GUI.Label(new Rect(x,y,w,h),line,text);
    }
    bool Button(float x,float y,float w,float h,string title,bool live=true,bool active=false,int size=18)
    {
        var rect=new Rect(x,y,w,h);
        bool hover=live&&rect.Contains(Event.current.mousePosition);
        Box(x,y,w,h,active?"D8AD68":hover?"815232":"2B211CEE");
        Box(x,y+h-2,w,2,live?"AB824C":"46352B");
        Label(x,y,w,h,title,size,!live?"87796B":active?"160E0B":"FFE8BF");
        return live&&GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }
    void OnGUI()
    {
        float s=Min(Screen.width/1280f,Screen.height/800f);
        GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));
        width=Screen.width/s;height=Screen.height/s;mid=width*.5f;
        text??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true};
        if(rules||paused||phase==Phase.Title){Menu();return;}
        Box(0,0,width,66,"0D0909DF");
        Label(14,0,290,34,$"ПЕЧАТЬ   {stage}   /   "+(endless?"∞":"5"),19,"E9B96D");
        Label(14,29,290,32,$"ЖИЗНИ   {lives}    •    "+(turn==0?"ПОДГОТОВКА":Duel?"ДУЭЛЬ":"ХОД   "+turn+" / 5"),16);
        Label(mid-260,0,520,65,$"ВЫ    {player:00}      :      {house:00}    ДИЛЕР",28);
        Label(width-325,0,310,64,"Дилер   /   "+(phase==Phase.Draft?"—":dealer<0?"скрыто":NameOf(dealer)),20,"E9B96D");
        if(phase!=Phase.Draft&&phase!=Phase.End&&status!=""){
            Box(mid-300,68,600,34,"601925ED");Label(mid-300,68,600,34,status,18);
        }
        float y=height-158;
        Box(mid-478,y-50,956,40,"100B0BD8");Label(mid-478,y-50,956,40,"« "+voice+" »",20);
        if(phase==Phase.Moving)return;
        Box(0,y,width,158);Box(0,y,width,2,"A77A44");
        if(phase==Phase.Draft){
            bool replace=bag.Count==3&&selected>=0;
            Label(0,y+6,width,33,replace?"Какой предмет отдать?":"Выберите артефакт  /  один заряд за раунд",21,"E9B96D");
            var cards=replace?bag:offers;
            for(int j=0;j<cards.Count;j++){
                int i=cards[j];float x=mid-192*cards.Count+j*384;
                if(Button(x,y+47,374,92,names[i]+"\n"+effects[i],true,false,17)){
                    if(replace)BeginRound(selected,j);
                    else if(bag.Count==3)selected=i;
                    else BeginRound(i);
                    return;
                }
            }
            if(bag.Count==3&&Button(width-203,y+5,186,34,replace?"Назад":"Оставить набор")){
                if(replace)selected=-1;else BeginRound();
            }
            return;
        }
        if(phase==Phase.Round||phase==Phase.End){
            Label(0,y+12,width,55,phase==Phase.End?won?"ВЫ СВОБОДНЫ":"ВАШЕ МЕСТО ЗАНЯТО   /   ПЕЧАТЕЙ СНЯТО: "+(stage-1):
                won?"ПЕЧАТЬ РАЗРУШЕНА":"ПОБЕДА ДИЛЕРА   /   −1 ЖИЗНЬ",29,"EABD77");
            if(Button(mid-155,y+80,310,54,phase==Phase.End?"В меню":"Дальше")){
                if(phase==Phase.End){ResetRoom();phase=Phase.Title;}
                else StartCoroutine(Continue());
            }
            return;
        }
        if(phase==Phase.Bet){
            string hint=selected==0?"Выберите число для магнита":selected==3?"Дополнительная ставка: цвет или пара":
                "Цвет +2   /   Пара +5   /   Число +9";
            if(clues.Count>0)hint="Глаз:   "+string.Join("    •    ",clues.Select(Num));
            if(target>0)hint="Магнит на "+target+"   /   выберите ставку";
            Label(10,y+6,480,38,hint,18,"F0BE75");
            for(int b=0;b<17;b++){
                float x=b<2?mid-128+b*133:b<7?mid-325+(b-2)*130:mid-325+(b-7)*65;
                float yy=b<2?y+7:b<7?y+54:y+105;
                if(Button(x,yy,b<7?125:60,43,NameOf(b),Legal(b),bet==b||extra==b))Pick(b);
            }
            Label(width-348,y+16,323,40,"Вы: "+NameOf(bet)+(extra>=0?"  +  "+NameOf(extra):""),21);
            if(Button(width-326,y+66,280,69,"КРУТИТЬ",Ready,true,22))StartCoroutine(Spin());
        }else{
            Label(mid-340,y+12,680,64,$"Выпало   {Num(result)}    /    Вы +{award}    •    Дилер +{profit}",28,"EABD77");
            Label(mid-320,y+81,640,45,phase==Phase.Review?"Можно вмешаться до подсчёта очков":"Очки записаны",19);
            if(Button(width-320,y+48,280,66,phase==Phase.Review?"Принять результат":turn<5?"Следующий ход":"Итог раунда")){
                if(phase==Phase.Review)Settle();else Advance();
                return;
            }
        }
        for(int j=0;j<bag.Count;j++){
            int i=bag[j];float yy=y+47+j*35;
            if(Button(24,yy,268,32,names[i]+(spent.Contains(i)?"   ×":""),Usable(i),selected==i,16))Use(i);
            if(new Rect(24,yy,268,32).Contains(Event.current.mousePosition)){
                Box(24,y-133,355,80);Label(34,y-133,335,80,effects[i],17);
            }
        }
    }
    void Menu()
    {
        float y=height*.5f;
        if(rules){
            Box(mid-455,y-290,910,580);
            Label(mid-425,y-266,850,64,"ДОГОВОР  /  ПРАВИЛА",32,"E7B66D");
            Label(mid-400,y-205,800,400,
                "Снимите пять печатей до потери трёх жизней. За пять вращений наберите больше очков, чем дилер. Проигрыш отнимает жизнь: печать придётся сыграть снова.\n\n"+
                "ЛКМ по сукну или кнопке — ставка. Повторять ставку дилера нельзя. Можно пересекаться: оба получат очки. Нечётные красные, чётные чёрные. Цвет даёт 2, пара 5, число 9. Проклятия 0 и 00 дают только дилеру 1 очко.\n\n"+
                "Наведите на предмет, чтобы прочесть эффект. За ход можно применить один до и один после вращения. Секундомер и чек работают после остановки. Заряды вернутся в следующем раунде.\n\n"+
                "Ничья — дуэль цветов без проклятий и предметов. Правила дома показаны сверху. Звонок запускает колесо. ПКМ — осмотреться, Esc — пауза.",20);
            if(Button(mid-120,y+208,240,54,"Назад"))rules=false;
            return;
        }
        Box(0,0,width*.37f,height,"0B0808DA");
        float x=width*.185f-190;
        Label(x,y-248,380,46,"L   A   S   T      B   E   T",21,"DAA969");
        Label(x-24,y-188,428,132,paused?"ПАУЗА":"ПОСЛЕДНЯЯ\nСТАВКА",48);
        if(Button(x,y-19,380,59,paused?"Продолжить":"Подписать договор",true,true,22)){
            if(paused)Pause(false);else NewGame(false);
        }
        if(Button(x,y+51,380,52,"Правила"))rules=true;
        if(!paused&&Button(x,y+114,380,52,"Бесконечная игра",PlayerPrefs.HasKey("free")))NewGame(true);
        if(Button(x,y+177,380,52,"Выйти из игры"))Application.Quit();
        Label(x,y+250,380,48,"ПКМ   /   осмотреться     •     Esc   /   пауза",16,"CAAB83");
    }
}
