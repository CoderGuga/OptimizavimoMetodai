using System;
using System.Collections.Generic;

class NiutonoMetodas
{
    public delegate double MathOperation(double x);

    public float min;
    public int iterCount, funcCallCount;
    public List<float> mins = new();

    public void Operacija(
        float x0,
        MathOperation df,
        MathOperation ddf,
        float eps = 0.0001f,
        int maxIter = 1000)
    {
        float x = x0;

        while (iterCount < maxIter)
        {
            float dfx = (float)df(x);
            float ddfx = (float)ddf(x);
            funcCallCount += 2;

            x = x - dfx / ddfx;
            iterCount++;

            if (Math.Abs(dfx) < eps)
                break;

            if (Math.Abs(ddfx) < 1e-8f)
                throw new Exception("Second derivative too close to zero");

            mins.Add(x);
        }

        min = x;
    }
}