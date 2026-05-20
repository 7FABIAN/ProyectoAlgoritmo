using System;
using MySql.Data.MySqlClient;

public class db 
{
    public static MySqlConnection Conectar() 
    {
        // Se agrega SslMode=none para evitar el error de autenticación SSL
        return new MySqlConnection("server=localhost;database=plataforma_educativa;uid=root;pwd=;SslMode=none;");
    }
}