using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class LastBet
{
    const string Gold="C28B44", Wood="Walnut", Ink="171317", Ivory="E0CFB0", Wine="691825", Fire="!FFB85A";
    readonly Dictionary<string,Material> palette=new();
    Transform wheel,ball,head,face,handL,handR,door,coin,bonus,bell,globe;
    readonly List<Transform> guests=new(), lamps=new();
    readonly List<Light> lights=new();
    Camera cam;
    TextMesh crt;
    Light bulb;
    float gloom, zoom, gesture, lookX,lookY;
    readonly V center=new(-.665f,.06f,0);
    static V P(float x,float y,float z)=>new(x,y,z);
    static V Rad(float a,float r)=>P(Sin(a*Deg2Rad)*r,0,Cos(a*Deg2Rad)*r);
    Transform Group(Transform parent,V pos,string title)
    {
        var t=new GameObject(title).transform;
        t.SetParent(parent,false);t.localPosition=pos;return t;
    }
    Material Paint(string key)
    {
        if(palette.TryGetValue(key,out var m))return m;
        bool lit=key.StartsWith("!");
        m=new Material(Shader.Find(lit?"Unlit/Color":"Standard"));
        if(ColorUtility.TryParseHtmlString("#"+key.TrimStart('!'),out Color c))m.color=c;
        else m.mainTexture=Resources.Load<Texture2D>(key);
        if(!lit){
            m.SetFloat("_Glossiness",key==Gold?.62f:.18f);
            if(key==Gold)m.SetFloat("_Metallic",.48f);
        }
        palette.Add(key,m);return m;
    }
    Transform Shape(Transform p,V pos,V size,string mat,PrimitiveType type=PrimitiveType.Cube)
    {
        var g=GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        var t=g.transform;t.SetParent(p,false);t.localPosition=pos;t.localScale=size;
        g.GetComponent<Renderer>().sharedMaterial=Paint(mat);return t;
    }
    Transform Orb(Transform p,V pos,V size,string m)=>Shape(p,pos,size,m,PrimitiveType.Sphere);
    Transform Disc(Transform p,V pos,float r,float h,string m)=>Shape(p,pos,P(r*2,h/2,r*2),m,PrimitiveType.Cylinder);
    Transform Panel(Transform p,V pos,float w,float h,string m)
    {
        var t=Shape(p,pos,P(w,h,1),m,PrimitiveType.Quad);t.localEulerAngles=P(90,0,0);return t;
    }
    Transform Rod(Transform p,V a,V b,float r,string m)
    {
        var t=Disc(p,(a+b)/2,r,(b-a).magnitude,m);t.up=p.TransformDirection(b-a);return t;
    }
    Light Lamp(Transform p,V at,float range,float power)
    {
        var l=Group(p,at,"Tungsten").gameObject.AddComponent<Light>();
        l.range=range;l.intensity=power;l.color=new Color(1,.73f,.47f);return l;
    }
    void Start()
    {
        Application.targetFrameRate=90;
        cam=Camera.main;
        cam.gameObject.AddComponent<Film>();
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
        cam.nearClipPlane=.018f;cam.fieldOfView=57;
        RenderSettings.skybox=null;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.fog=true; RenderSettings.fogColor=new Color(.025f,.009f,.009f);
        RenderSettings.fogMode=FogMode.Exponential;RenderSettings.fogDensity=.053f;
        Room(); Table(); Host(); AudioSetup(); ResetRoom();
        voice="Пять печатей. Три жизни. И всего одна дверь.";
    }
    void Room()
    {
        var hall=Group(transform,V.zero,"Grand salon");
        Panel(hall,P(0,-.8f,4),26,23,"Carpet");Paint("Carpet").mainTextureScale=new Vector2(16,14);
        Shape(hall,P(0,3.8f,4),P(26,.2f,23),Wood);
        Shape(hall,P(0,1.4f,14),P(26,5,.3f),Wine);
        door=Group(hall,P(0,0,13.7f),"Exit");
        Shape(door,P(0,.6f,0),P(2.4f,3.6f,.2f),Gold);
        Shape(door,P(0,.6f,-.15f),P(2.2f,3.4f,.18f),Wood);
        for(int s=-1;s<=1;s+=2){
            Shape(hall,P(s*11,1.4f,4),P(.2f,5,23),Wine);
            for(int j=0;j<4;j++){
                var col=Group(hall,P(s*4.6f,0,1.5f+j*3.6f),"Pillar");
                Disc(col,P(0,1.45f,0),.26f,4.5f,Wood);
                foreach(float y in new[]{-.68f,-.5f,2.95f,3.3f,3.56f})Disc(col,P(0,y,0),.38f,.12f,Gold);
                Shape(hall,P(s*(2+j*2),1.4f,13.76f),P(.08f,4.6f,.2f),Gold);
                for(int k=0;k<2;k++){
                    var t=Group(hall,P(s*(2.55f+k*5.1f),0,2.4f+j*3.25f),"Salon");
                    Disc(t,V.zero,.84f,.15f,Wood);Disc(t,V.up*.08f,.8f,.025f,"Felt");
                    Disc(t,V.down*.45f,.19f,.8f,Wood);
                    Disc(t,V.up*2.85f,.022f,1.7f,Gold);
                    Disc(t,V.up*2.02f,.48f,.07f,Gold);
                    var glow=Group(t,V.up*2.04f,"Chandelier");lamps.Add(glow);
                    for(int i=0;i<6;i++){
                        var a=Rad(i*60,.43f);
                        Disc(t,a+V.up*2.12f,.06f,.15f,Gold);
                        Orb(glow,a+V.up*.2f,P(.105f,.21f,.105f),Fire);
                    }
                    Orb(glow,V.down*.1f,P(.57f,.23f,.57f),Fire);
                    lights.Add(Lamp(t,V.up*1.52f,5,2));
                    for(int i=0;i<3;i++){
                        var q=Rad(i*120+15,.98f);
                        var seat=Group(t,q,"Velvet chair");seat.forward=q.normalized;
                        Shape(seat,P(0,.01f,.22f),P(.5f,.77f,.1f),Wine);
                        Shape(seat,V.down*.32f,P(.52f,.14f,.5f),Wood);
                        Disc(seat,V.down*.58f,.065f,.45f,Gold);
                        var u=Group(seat,V.zero,"Patron");guests.Add(u);
                        Orb(u,V.up*.1f,P(.51f,.82f,.34f),i==1?"44212A":"252029");
                        Disc(u,V.up*.5f,.086f,.25f,"AF7758");
                        Orb(u,P(0,.61f,-.04f),P(.23f,.32f,.25f),"AE7754");
                        Orb(u,P(0,.69f,0),P(.26f,.23f,.27f),Ink);
                        for(int f=-1;f<=1;f+=2)Orb(u,P(f*.047f,.615f,-.15f),P(.046f,.024f,.018f),Ink);
                        if(i==2){Disc(u,V.up*.73f,.21f,.025f,Ink);Disc(u,V.up*.8f,.14f,.15f,Ink);}
                        for(int f=-1;f<=1;f+=2)Rod(u,P(f*.2f,.34f,0),P(f*.26f,.13f,-.36f),.071f,Ink);
                    }
                }
            }
        }
        Disc(transform,V.up*2.92f,.015f,1.65f,Ink);
        Disc(transform,V.up*2.1f,.26f,.07f,Gold);
        globe=Orb(transform,V.up*1.97f,P(.18f,.25f,.18f),Fire);
        bulb=Lamp(transform,P(0,1.58f,-.29f),3.7f,2.7f);
        bulb.shadows=LightShadows.Soft;bulb.shadowBias=.012f;
    }
    void Table()
    {
        var t=Group(transform,V.zero,"Last Bet");
        Shape(t,V.down*.115f,P(2.55f,.18f,1.55f),Wood);
        Shape(t,V.down*.03f,P(2.49f,.026f,1.49f),Gold);
        Shape(t,V.down*.016f,P(2.44f,.03f,1.44f),"Felt");
        Panel(t,P(.386f,.002f,-.066f),1.15f,.575f,"Bets");
        Disc(t,center-V.up*.03f,.495f,.095f,Wood);Disc(t,center+V.up*.02f,.47f,.018f,Gold);
        wheel=Group(t,center+V.up*.031f,"Twelve");
        Disc(wheel,V.zero,.459f,.012f,Ink);
        // Circular UV mesh keeps the felt visible outside the wheel.
        var mesh=new Mesh();var vertices=new V[98];var uv=new Vector2[98];var tris=new int[288];
        uv[0]=Vector2.one*.5f;
        for(int i=0;i<=96;i++){
            V a=Rad(i*3.75f,.5f);vertices[i+1]=a*.9f;uv[i+1]=new Vector2(.5f+a.x,.5f+a.z);
            if(i<96){tris[3*i+1]=i+1;tris[3*i+2]=i+2;}
        }
        mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateNormals();
        var top=Group(wheel,V.up*.008f,"Inlay").gameObject;
        top.AddComponent<MeshFilter>().mesh=mesh;top.AddComponent<MeshRenderer>().sharedMaterial=Paint("Wheel");
        for(int i=0;i<12;i++){
            V v=Rad(i*30+15,1);
            Rod(wheel,v*.269f+V.up*.012f,v*.446f+V.up*.012f,.004f,Gold);
        }
        Disc(wheel,V.up*.032f,.15f,.045f,Wood);Disc(wheel,V.up*.09f,.033f,.14f,Gold);
        Orb(wheel,V.up*.17f,V.one*.085f,Gold);
        for(int i=0;i<4;i++)Rod(wheel,V.up*.135f,V.up*.135f+Rad(90*i,.115f),.012f,Gold);
        ball=Orb(t,wheel.position+V.up*.035f+V.forward*.335f,V.one*.047f,"!FFF7CC");
        coin=Disc(t,V.zero,.043f,.018f,Gold);bonus=Disc(t,V.zero,.04f,.019f,"B482DD");
        bell=Group(t,P(.995f,.015f,-.475f),"Bell");
        Disc(bell,V.zero,.131f,.045f,Wood);Orb(bell,V.up*.046f,P(.213f,.133f,.213f),Gold);
        Disc(bell,V.up*.132f,.028f,.05f,Gold);
        for(int i=0;i<6;i++)for(int j=0;j<4+i%3;j++)
            Disc(t,P(-.92f+i*.093f,.01f+j*.018f,-.55f),.042f,.016f,j%2==0?Ivory:i%2==0?Wine:Ink);
        var tv=Group(t,P(.813f,.214f,.504f),"CRT");tv.localEulerAngles=P(-12,23,0);
        Shape(tv,V.zero,P(.65f,.427f,.32f),Wood);
        Shape(tv,V.back*.16f,P(.608f,.39f,.04f),Gold);
        Shape(tv,V.back*.187f,P(.574f,.346f,.029f),"!092419");
        crt=Group(tv,P(-.26f,.143f,-.204f),"Score").gameObject.AddComponent<TextMesh>();
        crt.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        crt.GetComponent<MeshRenderer>().sharedMaterial=crt.font.material;
        crt.characterSize=.0115f;crt.fontSize=44;crt.color=new Color(.54f,1,.48f);
    }
    void Host()
    {
        var h=Group(transform,P(0,0,.91f),"The Host");
        Shape(h,P(0,.015f,.28f),P(.65f,1.12f,.16f),Wood);
        Orb(h,P(0,.06f,.22f),P(.62f,1.06f,.19f),Wine);
        Orb(h,P(0,.092f,0),P(.61f,.93f,.37f),Wine);
        Orb(h,P(0,.388f,-.1f),P(.27f,.32f,.16f),Ivory);
        Disc(h,V.up*.53f,.092f,.25f,"AD785E");
        for(int i=0;i<4;i++)Orb(h,P(0,.3f-i*.078f,-.19f),V.one*.024f,Gold);
        for(int s=-1;s<=1;s+=2){
            Rod(h,P(.18f*s,.48f,-.115f),P(.03f*s,.23f,-.18f),.034f,Ink);
            Orb(h,P(.05f*s,.451f,-.185f),P(.11f,.068f,.052f),Ink);
            V elbow=P(.44f*s,.089f,-.21f);
            Rod(h,P(.23f*s,.389f,0),elbow,.092f,Ivory);
            Orb(h,P(.23f*s,.389f,0),V.one*.18f,Ivory);
            Rod(h,elbow,P(.24f*s,.076f,-.49f),.074f,Ivory);
            Glove(h,P(.205f*s,.064f,-.53f),s,true);
        }
        head=Group(h,P(0,.693f,-.075f),"Mask");
        handL=Glove(transform,V.down,-1,false);handR=Glove(transform,V.down,1,false);
    }
    Transform Glove(Transform parent,V pos,int s,bool host)
    {
        var g=Group(parent,pos,"Glove");
        if(host)g.localEulerAngles=P(0,180+s*19,0);
        Orb(g,V.zero,P(.133f,.082f,.16f),Ink);
        for(int i=0;i<4;i++)
            Rod(g,P((i-1.5f)*.03f,0,.035f),P((i-1.5f)*.037f,-.017f,.168f-Abs(i-1.5f)*.02f),.014f,Ink);
        Rod(g,P(0,0,-.012f),P(-s*.083f,.01f,.076f),.021f,Ink);
        if(!host)Rod(g,V.back*.055f,P(s*.09f,-.09f,-.55f),.069f,"26202A");
        return g;
    }
    void Mask()
    {
        if(face)Destroy(face.gameObject);
        face=Group(head,V.zero,"Face "+Form);
        string skin=new[]{"CD9674","E7D7BF","B7A698","893934","36202B"}[Form];
        Orb(face,V.zero,P(.292f,.38f,.302f),Form==4?Ink:skin);
        Orb(face,P(0,-.066f,-.059f),P(.238f,.256f,.218f),skin);
        Orb(face,P(0,-.028f,-.161f),P(.046f,.109f,.049f),skin);
        if(Form<3)Orb(face,P(0,.117f,.031f),P(.313f,.188f,.311f),Ink);
        if(Form==0)Orb(face,P(0,-.117f,-.155f),P(.102f,.011f,.013f),"552A23");
        for(int s=-1;s<=1;s+=2){
            Orb(face,P(s*.06f,.004f,-.144f),P(.086f,.049f,.035f),Ink);
            Orb(face,P(s*.057f,.003f,-.162f),V.one*(Form<2?.014f:.023f),Form<2?Ivory:"!FF3B12");
            Rod(face,P(.022f*s,.035f,-.153f),P(.104f*s,.052f,-.119f),.007f,Ink);
            if(Form==0)Orb(face,P(s*.139f,-.024f,0),P(.043f,.093f,.052f),skin);
            if(Form>=1&&(s==1||Form>=2)){
                Rod(face,P(.063f*s,-.013f,-.162f),P(.042f*s,-.065f,-.163f),.004f,Ink);
                Rod(face,P(.042f*s,-.065f,-.163f),P(.082f*s,-.103f,-.134f),.004f,Ink);
            }
            if(Form>=2){
                V from=P(.106f*s,.107f,0);
                for(int j=0;j<Form*3;j++){
                    float a=(65-j*10)*Deg2Rad;
                    V to=from+P(s*Sin(a),Cos(a),.13f)*.031f;
                    Rod(face,from,to,.045f*(1-j/(Form*3f)),Form==4?Ivory:Ink);from=to;
                }
            }
        }
        if(Form>=3)for(int j=-5;j<=5;j++)
            Shape(face,P(j*.016f,-.119f+j*j*.001f,-.158f+j*j*.001f),P(.013f,.024f+Form*.004f,.02f),Ivory);
    }
}
