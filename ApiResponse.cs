using System;
using System.Collections.Generic;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T Data { get; set; }
    public string ErrorMessage { get; set; }
}

// Agregamos esta versión simple para evitar que el compilador se maree
public class ApiResponse
{
    public bool Success { get; set; }
    public object Data { get; set; }
    public string ErrorMessage { get; set; }
}