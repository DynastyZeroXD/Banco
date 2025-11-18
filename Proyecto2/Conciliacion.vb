Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Conciliacion
    Private Sub ButtonCerrar_Click(sender As Object, e As EventArgs) Handles ButtonCerrar.Click
        Me.Close()
    End Sub
    Private Sub form_load(sender As Object, e As EventArgs) Handles MyBase.Load
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "dd 'de' MMMM 'de' yyyy"
    End Sub
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        'Validación de las fechas
        Dim mes As Integer = DateTimePicker1.Value.Month
        Dim anio As Integer = DateTimePicker1.Value.Year
        Dim fechaAnterior As Date = DateTimePicker1.Value.AddMonths(-1)
        TextBoxFecha1.Text = fechaAnterior.ToString("dd 'de' MMMM 'de' yyyy")
        TextBoxFecha2.Text = DateTimePicker1.Value.ToString("dd 'de' MMMM 'de' yyyy")
        TextBoxFecha3.Text = DateTimePicker1.Value.ToString("dd 'de' MMMM 'de' yyyy")
        TextBoxFecha4.Text = DateTimePicker1.Value.ToString("dd 'de' MMMM 'de' yyyy")
        'Busqueda de los montos en la base de datos
        Try
            AbrirConexion()
            'Buscar monto de depósitos bancarios
            Dim consultaDepositos As New MySqlCommand("SELECT SUM(monto) FROM deposito 
            WHERE MONTH(fecha_deposito) = @mes AND YEAR(fecha_deposito) = @anio", conexion)
            consultaDepositos.Parameters.AddWithValue("@mes", mes)
            consultaDepositos.Parameters.AddWithValue("@anio", anio)
            Dim resultadoDepositos As Object = consultaDepositos.ExecuteScalar()
            If resultadoDepositos IsNot DBNull.Value Then
                Dim monto As Decimal = Convert.ToDecimal(resultadoDepositos)
                TextBox3.Text = monto.ToString("F2")
                TextBox5.Text = monto.ToString("F2")
            Else
                TextBox3.Text = "0.00"
                TextBox5.Text = "0.00"
            End If
            'Buscar monto de cheques anulados
            Dim consultaAnulados As New MySqlCommand("SELECT SUM(monto_numerico) FROM cheque
            WHERE MONTH(fecha_cheque) = @mes AND YEAR(fecha_cheque) = @anio AND estado_cheque = 'anulado'", conexion)
            consultaAnulados.Parameters.AddWithValue("@mes", mes)
            consultaAnulados.Parameters.AddWithValue("@anio", anio)
            Dim resultadoAnulados As Object = consultaAnulados.ExecuteScalar()
            If resultadoAnulados IsNot DBNull.Value Then
                Dim monto As Decimal = Convert.ToDecimal(resultadoAnulados)
                TextBox4.Text = monto.ToString("F2")
            Else
                TextBox4.Text = "0.00"
            End If
            'Buscar monto de cheques girados
            Dim consultaGirados As New MySqlCommand("SELECT SUM(monto_numerico) FROM cheque
            WHERE MONTH(fecha_cheque) = @mes AND YEAR(fecha_cheque) = @anio AND estado_cheque = 'girado'", conexion)
            consultaGirados.Parameters.AddWithValue("@mes", mes)
            consultaGirados.Parameters.AddWithValue("@anio", anio)
            Dim resultadoGirados As Object = consultaGirados.ExecuteScalar()
            If resultadoGirados IsNot DBNull.Value Then
                Dim monto As Decimal = Convert.ToDecimal(resultadoGirados)
                TextBox7.Text = monto.ToString("F2")
                TextBox8.Text = "(" & monto.ToString("F2") & ")"
                TextBox12.Text = monto.ToString("F2")
                TextBox13.Text = "(" & monto.ToString("F2") & ")"
            Else
                TextBox7.Text = "0.00"
                TextBox8.Text = "0.00"
                TextBox12.Text = "0.00"
                TextBox13.Text = "(0.00)"
            End If
            'Buscar monto de depósitos en tránsito
            Dim consultaDepositosTransito As New MySqlCommand("SELECT SUM(monto) FROM deposito 
            WHERE MONTH(fecha_deposito) = @mes AND YEAR(fecha_deposito) = @anio AND estado_deposito = 'transito'", conexion)
            consultaDepositosTransito.Parameters.AddWithValue("@mes", mes)
            consultaDepositosTransito.Parameters.AddWithValue("@anio", anio)
            Dim resultadoDepositosTransito As Object = consultaDepositosTransito.ExecuteScalar()
            If resultadoDepositosTransito IsNot DBNull.Value Then
                Dim monto As Decimal = Convert.ToDecimal(resultadoDepositosTransito)
                TextBox11.Text = monto.ToString("F2")
            Else
                TextBox11.Text = "0.00"
            End If
        Catch ex As Exception
            MsgBox("Error al obtener los montos " & ex.Message)
        Finally
            CerrarConexion()
        End Try
    End Sub
    Private Sub ButtonRegistrar_Click(sender As Object, e As EventArgs) Handles ButtonRegistrar.Click
        'Validación de los campos
        If String.IsNullOrWhiteSpace(TextBox2.Text) OrElse String.IsNullOrWhiteSpace(TextBox10.Text) Then
            MsgBox("Los campos estan vacios.")
            Return
            'Validar de que haya balance al final
        ElseIf TextBox9.Text <> TextBox14.Text Then
            MsgBox("Los montos no coinciden.")
            Return
        End If
    End Sub
End Class