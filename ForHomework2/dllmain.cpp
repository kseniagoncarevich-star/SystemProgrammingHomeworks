// dllmain.cpp : Определяет точку входа для приложения DLL.
#include "pch.h"

extern "C" 
{
    __declspec(dllexport) double Add(double a, double b) 
    {
        return a + b;
    }

    __declspec(dllexport) double Subtract(double a, double b) 
    {
        return a - b;
    }

    __declspec(dllexport) double Multiply(double a, double b) 
    {
        return a * b;
    }

    __declspec(dllexport) double Divide(double a, double b) 
    {
        if (b == 0) 
        {
            return 0;
        }
        return a / b;
    }
}

