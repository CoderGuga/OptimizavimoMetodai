using System;
using System.Collections.Generic;

class AuksinisPjuvis
{
    public delegate double MathOperation(double x);

    public float min;
    public int iterCount, funcCallCount;
    public List<float> mins = new();

    public void Operacija(
        float l,
        float r,
        MathOperation mathOperation,
        float eps = 0.0001f,
        int maxIter = 1000)
    {
        const float phi = 0.6180339887f; // (sqrt(5) - 1) / 2

        float x1 = r - phi * (r - l);
        float x2 = l + phi * (r - l);

        float f1 = (float)mathOperation(x1);
        float f2 = (float)mathOperation(x2);
        funcCallCount += 2;

        while ((r - l) > eps && iterCount < maxIter)
        {
            mins.Add((l + r) / 2);

            if (f1 < f2)
            {
                r = x2;
                x2 = x1;
                f2 = f1;

                x1 = r - phi * (r - l);
                f1 = (float)mathOperation(x1);
                funcCallCount++;
            }
            else
            {
                l = x1;
                x1 = x2;
                f1 = f2;

                x2 = l + phi * (r - l);
                f2 = (float)mathOperation(x2);
                funcCallCount++;
            }

            iterCount++;
        }

        min = (l + r) / 2;
    }
}