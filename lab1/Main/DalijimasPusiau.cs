using System;

class DalijimasPusiau
{
    public delegate double MathOperation(double x);

    public float min;
    public int iterCount, funcCallCount;
    public List<float> mins = new();
    public void Operacija(float l, float r, MathOperation mathOperation, float eps = 0.0001f, int maxIter = 1000)
    {
        float xm, x1, x2, bigL;
        float Fxm, Fx1, Fx2;

        while (r - l > eps && iterCount < maxIter)
        {

            xm = (l + r) / 2;
            Fxm = (float)mathOperation(xm);
            funcCallCount++;
        
            bigL = r - l;
                    
            x1 = l + bigL / 4;
            x2 = r - bigL / 4;
            
            Fx1 = (float)mathOperation(x1);
            Fx2 = (float)mathOperation(x2);

            funcCallCount += 2;
            iterCount++;

            mins.Add(xm);

            if (Fx1 < Fxm)
            {
                r = xm;
                xm = x1;
            }
            else if (Fx2 < Fxm)
            {
                l = xm;
                xm = x2;
            }
            else
            {
                l = x1;
                r = x2;
            }
        }

        min = (l + r) / 2;
    }
}