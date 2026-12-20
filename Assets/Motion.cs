using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class LastBet
{
    AudioSource fx,music;
    readonly Dictionary<int,AudioClip> sounds=new();
    float clock;
    float escape;
    Transform usedProp;
    void AudioSetup()
    {
        fx=gameObject.AddComponent<AudioSource>();music=gameObject.AddComponent<AudioSource>();
        var data=new float[24000*16];
        int[] notes={45,52,55,60,59,55,52,48,41,48,52,57,56,52,47,44};
        for(int i=0;i<data.Length;i++){
            float t=i/24000f, beat=t%1, f=2*PI*440*Pow(2,(notes[(int)t]-69)/12f);
            data[i]=.085f*(Sin(t*2*PI*55)+.45f*Sin(t*2*PI*55.25f))+
                .085f*Exp(-beat*4)*(Sin(f*beat)+.44f*Sin(f*beat*1.498f)+.23f*Sin(f*beat*2.002f));
        }
        music.clip=AudioClip.Create("Empty seats",data.Length,1,24000,false);
        music.clip.SetData(data,0);music.loop=true;music.Play();
    }
    void Sound(int f,float length,float volume=.38f)
    {
        int key=f*10000+(int)(length*1000);
        if(!sounds.TryGetValue(key,out var clip)){
            var a=new float[(int)(24000*length)];
            for(int i=0;i<a.Length;i++){
                float t=i/24000f;
                a[i]=Exp(-6*t/length)*(.64f*Sin(2*PI*t*f)+.28f*Sin(2*PI*t*f*2.4f)+.08f*Random.Range(-1f,1f));
            }
            clip=AudioClip.Create("Strike",a.Length,1,24000,false);
            clip.SetData(a,0);sounds[key]=clip;
        }
        fx.PlayOneShot(clip,volume);
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(rules)rules=false;
            else if(phase!=Phase.Title)Pause(!paused);
        }
        if(paused||rules)return;
        if(Input.GetMouseButton(1)){
            lookX=Clamp(lookX+Input.GetAxis("Mouse X")*2,-78,78);
            lookY=Clamp(lookY-Input.GetAxis("Mouse Y")*2,-40,34);
        }else{lookX=Lerp(lookX,0,Time.deltaTime*8);lookY=Lerp(lookY,0,Time.deltaTime*8);}
        float time=Time.time;
        cam.transform.position=V.Lerp(P(0,.77f+Sin(time*1.4f)*.003f,-1.79f+gesture*.23f),center+P(0,1.15f,-.2f),zoom);
        cam.transform.rotation=Quaternion.Slerp(Quaternion.Euler(16.6f+gesture*12+lookY,lookX,0),Quaternion.Euler(80,0,0),zoom);
        if(escape>0){
            cam.transform.position=V.Lerp(cam.transform.position,P(-.95f,1.15f,-.5f),escape);
            cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.Euler(3,4,0),escape);
        }
        if(phase!=Phase.End){
            head.localEulerAngles=P(zoom*23+4*Sin(time*1.35f),-zoom*29+5*Sin(time*.7f),Form*2*Sin(time*2)+
                (Form>2?Pow(Max(0,Sin(time*4)),35)*12:0));
            bulb.intensity=2.85f-.2f*gloom-(gloom>=2?.46f*Pow(Max(0,Sin(time*13)),12):0);
        }
        if(time>=clock){
            clock=time+(lives==1?.68f:1);
            Sound(lives==1?66:1090,lives==1?.37f:.055f,lives==1?.46f:.085f);
        }
        crt.text=$"SEAL    {Max(stage,1):00}\nLIFE    {lives:00}\nSPIN    {turn:00}\nYOU     {player:00}\nHOUSE   {house:00}";
        if(phase==Phase.Bet&&Input.GetMouseButtonDown(0)&&Input.mousePosition.y>Screen.height*.21f){
            var ray=cam.ScreenPointToRay(Input.mousePosition);
            if(new Plane(V.up,0).Raycast(ray,out float dist)){
                V at=ray.GetPoint(dist);
                float x=(at.x+.189f)/1.15f;
                float row=(.2215f-at.z)/.575f;
                if(x>=0&&x<1&&row>=0&&row<=1)
                    Pick(row<.34f?7+(int)(10*x):row<.63f?2+(int)(5*x):(int)(2*x));
                else if(V.Distance(at,bell.position)<.2f&&Ready)StartCoroutine(Spin());
            }
        }
    }
    void Pause(bool value){paused=value;Time.timeScale=value?0:1;AudioListener.pause=value;}
    void ResetRoom()
    {
        gloom=zoom=gesture=escape=0; stage=1;lives=3;turn=player=house=0;
        globe.gameObject.SetActive(true);
        coin.gameObject.SetActive(false);bonus.gameObject.SetActive(false);
        foreach(var g in guests){g.gameObject.SetActive(true);g.localPosition=V.zero;}
        door.localPosition=P(0,0,13.7f);
        bulb.intensity=2.85f;Mask();Lighting();
    }
    void Lighting()
    {
        RenderSettings.ambientLight=Color.Lerp(new Color(.108f,.072f,.076f),new Color(.008f,.003f,.006f),gloom/4);
        music.volume=.72f-.15f*gloom;
        for(int i=0;i<lights.Count;i++){
            float amount=Clamp01(4-i%4-gloom);
            lights[i].intensity=amount*(1.68f-.28f*gloom);
            lamps[i].gameObject.SetActive(amount>.3f);
        }
    }
    IEnumerator Darken()
    {
        Sound(75,1.5f);
        for(float t=0;t<1;t+=Time.deltaTime/2.6f){
            gloom=Form-1+t;Lighting();
            for(int i=0;i<guests.Count;i++)if(i%4==Form-1){
                var g=guests[i];float f=SmoothStep(0,1,Clamp01((t-.18f)*1.3f));
                g.localPosition=V.up*(.31f*SmoothStep(0,1,t*5)+.035f*Sin(45*t))+
                    g.parent.InverseTransformDirection(P(Sign(g.parent.position.x)*10*f,0,f*5));
            }
            yield return null;
        }
        for(int i=0;i<guests.Count;i++)if(i%4==Form-1)guests[i].gameObject.SetActive(false);
        gloom=Form;Lighting();Mask();Sound(96,.8f);
    }
    IEnumerator Exit()
    {
        Sound(98,2);
        var opening=Shape(transform,P(0,.65f,13.89f),P(2.28f,3.35f,.04f),"!FFEDAC");
        for(float t=0;t<1&&phase==Phase.End;t+=Time.deltaTime/2){
            door.localPosition=P(SmoothStep(0,2.7f,t),0,13.7f);
            escape=SmoothStep(0,1,t);
            bulb.intensity=2*(1-t);yield return null;
        }
        if(phase==Phase.End){bulb.intensity=0;globe.gameObject.SetActive(false);}
        while(phase==Phase.End)yield return null;
        Destroy(opening.gameObject);
    }
    static V Spot(int b)=>P(.386f+1.15f*((b<2?(b+.5f)/2:b<7?(b-1.5f)/5:(b-6.5f)/10)-.5f),.018f,b<2?-.22f:b<7?-.066f:.094f);
    void Mark()
    {
        coin.gameObject.SetActive(bet>=0);bonus.gameObject.SetActive(extra>=0);
        coin.position=Spot(bet);bonus.position=Spot(extra);
    }
    IEnumerator Roll(int raw,int final)
    {
        if(usedProp)Destroy(usedProp.gameObject);
        Sound(1150,.8f);
        var start=wheel.eulerAngles.y;
        float end=start+720+Repeat(180-Slot(raw)*30-start,360);
        float a=Atan2(ball.position.x-wheel.position.x,ball.position.z-wheel.position.z)*Rad2Deg;
        float b=a-1440-Repeat(a-180,360);
        int tick=-1;
        for(float t=0;t<1;t+=Time.deltaTime/3.6f){
            zoom=SmoothStep(0,1,t*3.4f);
            float f=1-Pow(1-t,2);
            wheel.eulerAngles=P(0,Lerp(start,end,f),0);
            ball.position=wheel.position+Rad(Lerp(a,b,f),.335f+.086f*Sin(t*PI))+V.up*(.036f+.015f*Abs(Sin(83*t))*(1-t));
            if(tick!=(int)(f*48)){tick=(int)(f*48);Sound(740+tick%4*72,.063f,.26f);}
            yield return null;
        }
        wheel.eulerAngles=P(0,end,0);
        float delta=DeltaAngle(Slot(raw)*30,Slot(final)*30);
        if(raw!=final){
            Sound(330,.55f);
            for(float t=0;t<1;t+=Time.deltaTime*2){
                ball.position=wheel.position+Rad(180+delta*SmoothStep(0,1,t),.335f)+V.up*(.036f+.055f*Sin(PI*t));
                yield return null;
            }
        }
        ball.position=wheel.position+Rad(180+delta,.335f)+V.up*.036f;
        Sound(370,.24f);yield return new WaitForSeconds(.85f);
        for(float t=0;t<1;t+=Time.deltaTime*1.55f){zoom=1-SmoothStep(0,1,t);yield return null;}
        zoom=0;
    }
    IEnumerator Gesture(int id)
    {
        if(usedProp)Destroy(usedProp.gameObject);
        var prop=Group(transform,V.zero,names[id]);
        var breakage=Group(prop,V.zero,"Fracture");
        V mid=P(.18f,.48f,-.81f), pocket=P(.42f,-.31f,-.99f), end=P(.25f,.028f,-.52f);
        if(id==0){
            for(int s=-1;s<=1;s+=2){
                Shape(prop,P(s*.055f,0,0),P(.035f,.04f,.16f),Wine);
                Shape(prop,P(s*.055f,0,.08f),P(.035f,.04f,.04f),Ivory);
            }
            Shape(prop,P(0,0,-.076f),P(.14f,.041f,.039f),Wine);
            end=wheel.position+Rad(wheel.eulerAngles.y+Slot(target)*30,.35f)+V.up*.06f;
        }else if(id==1){
            Disc(prop,V.zero,.083f,.028f,Gold);Disc(prop,V.up*.016f,.071f,.01f,Ivory);
            Rod(prop,V.up*.023f,P(.035f,.023f,.039f),.004f,Ink);
            Disc(prop,V.forward*.09f,.016f,.024f,Gold);
            for(int i=0;i<12;i++){
                V r=Rad(i*30,1);
                Rod(prop,r*.054f+V.up*.023f,r*.065f+V.up*.023f,.002f,Ink);
                Rod(breakage,V.up*.025f,r*.069f+V.up*.025f,.0016f,Ink);
            }
            breakage.gameObject.SetActive(false);
        }else if(id==2){
            Orb(prop,V.zero,V.one*.139f,Ivory);
            Orb(prop,V.back*.056f,V.one*.069f,"3A8853");Orb(prop,V.back*.08f,V.one*.035f,Ink);
        }else if(id==3){
            Disc(prop,V.zero,.057f,.02f,"9254AE");Disc(prop,V.up*.012f,.04f,.008f,Gold);
            end=Spot(extra);
        }else{
            Shape(prop,V.zero,P(.15f,.004f,.244f),Ivory);
            for(int i=0;i<7;i++)Shape(prop,P(0,.003f,.09f-.023f*i),P(.11f,.002f,.004f),Ink);
            Disc(breakage,P(.02f,.006f,-.074f),.029f,.007f,Wine);breakage.gameObject.SetActive(false);
        }
        bool hit=false;
        for(float t=0;t<1;t+=Time.deltaTime/2.25f){
            float rise=SmoothStep(0,1,t*3),action=Clamp01((t-.34f)/.34f),drop=SmoothStep(0,1,(t-.68f)/.24f);
            gesture=rise*(1-SmoothStep(0,1,(t-.85f)*7));
            V point=V.Lerp(pocket,mid,rise), other=P(-.22f,.33f,-.8f);
            if(id==1)point=V.Lerp(point,P(.71f,.053f,-.77f),Pow(Sin(action*PI),5));
            if(id==2)point+=P(-.18f,.077f,-.27f)*Sin(action*PI);
            if(id==3)point=V.Lerp(point,other,action)+V.up*.24f*Sin(action*PI);
            if(id==4)point+=V.down*.16f*action;
            prop.position=V.Lerp(point,end,drop);
            prop.eulerAngles=P((-54+ (id==3?720*action:0))*(1-drop),id==0?180*action:0,id==2?30*Sin(PI*action):0);
            handR.position=(id==3&&action>0?mid:prop.position)+P(.06f,-.05f,-.042f);
            handL.position=id==4?prop.position+P(-.03f,.06f+.18f*Abs(Cos(action*PI)),0):
                (id==3&&action>=1?prop.position:other)+P(-.055f,-.05f,-.042f);
            handL.position+=V.down*(1-gesture);handR.position+=V.down*(1-gesture);
            if(!hit&&action>=.49f){
                hit=true;breakage.gameObject.SetActive(true);
                Sound(new[]{180,1810,87,1040,237}[id],.36f);
                if(id==1)Sound(257,.2f);
            }
            yield return null;
        }
        gesture=0;handL.position=handR.position=V.down;
        if(id==3)Destroy(prop.gameObject);
        else{
            usedProp=prop;
            Destroy(prop.gameObject,id==0?30:2.5f);
        }
    }
}
