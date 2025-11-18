Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Module ModuloConexionDB
    'Conexión a la base de datos
    'Crear objeto de la conexión
    Public conexion As New MySqlConnection("server=localhost;user=root;database=bancods8")
    'Abrir conexión
    Public Sub AbrirConexion()
        Try
            'Validar que la conexión esté cerrada antes de abrirla
            If conexion.State = ConnectionState.Closed Then conexion.Open()
        Catch ex As Exception
            MsgBox("Error al conectar: " & ex.Message)
        End Try
    End Sub
    'Cerrar conexión
    Public Sub CerrarConexion()
        Try
            'Validar que la conexión esté abierta antes de cerrarla
            If conexion.State = ConnectionState.Open Then conexion.Close()
        Catch ex As Exception
            MsgBox("Error al cerrar: " & ex.Message)
        End Try
    End Sub
End Module
