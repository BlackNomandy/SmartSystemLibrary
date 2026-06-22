Imports System.Data.SqlClient

Public Class DBConnection

    Public Shared con As New SqlConnection(
        "Server=localhost\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;")

End Class