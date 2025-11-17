using System;

struct Vector3D
{
    public double X, Y, Z;
    public Vector3D(double x, double y, double z){ X=x; Y=y; Z=z; }
    public Vector3D Mul(double n)=>new Vector3D(X*n, Y*n, Z*n);
    public Vector3D Add(Vector3D v)=>new Vector3D(X+v.X, Y+v.Y, Z+v.Z);
    public Vector3D Sub(Vector3D v)=>new Vector3D(X-v.X, Y-v.Y, Z-v.Z);
    public override string ToString()=>$"({X}, {Y}, {Z})";
}

struct DecNum
{
    public int V;
    public DecNum(int v){ V=v; }
    public string Bin()=>Convert.ToString(V,2);
    public string Oct()=>Convert.ToString(V,8);
    public string Hex()=>Convert.ToString(V,16).ToUpper();
}

struct RGB
{
    public int R,G,B;
    public RGB(int r,int g,int b){ R=r; G=g; B=b; }
    public string HEX()=>$"#{R:X2}{G:X2}{B:X2}";

    public (double,double,double) HSL()
    {
        double r=R/255.0, g=G/255.0, b=B/255.0;
        double max=Math.Max(r,Math.Max(g,b)), min=Math.Min(r,Math.Min(g,b));
        double h=0, l=(max+min)/2, d=max-min;
        double s=d==0?0:(l>0.5?d/(2-max-min):d/(max+min));
        if(d!=0)
        {
            if(max==r) h=(g-b)/d+(g<b?6:0);
            else if(max==g) h=(b-r)/d+2;
            else h=(r-g)/d+4;
            h*=60;
        }
        return (h,s*100,l*100);
    }

    public (double,double,double,double) CMYK()
    {
        double r=R/255.0, g=G/255.0, b=B/255.0;
        double k=1-Math.Max(r,Math.Max(g,b));
        if(k==1) return (0,0,0,1);
        return ((1-r-k)/(1-k),(1-g-k)/(1-k),(1-b-k)/(1-k),k);
    }
}

class Program
{
    static void Main()
    {
        Vector3D a=new Vector3D(1,2,3), b=new Vector3D(4,5,6);
        Console.WriteLine(a.Add(b));
        Console.WriteLine(a.Sub(b));
        Console.WriteLine(a.Mul(2));

        DecNum n=new DecNum(255);
        Console.WriteLine(n.Bin());
        Console.WriteLine(n.Oct());
        Console.WriteLine(n.Hex());

        RGB c=new RGB(120,200,255);
        Console.WriteLine(c.HEX());
        var hsl=c.HSL();
        Console.WriteLine($"{hsl.Item1:F2} {hsl.Item2:F2}% {hsl.Item3:F2}%");
        var cmyk=c.CMYK();
        Console.WriteLine($"{cmyk.Item1:F2} {cmyk.Item2:F2} {cmyk.Item3:F2} {cmyk.Item4:F2}");
    }
}
