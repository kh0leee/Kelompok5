Public Class ItemActivation
    Public Property Name As String
    Public Property Harga As Integer
    Public Property Stok As Integer

    ' Constructor dengan parameter
    Public Sub New(nama As String, harga As Integer, stok As Integer)
        Me.Name = nama
        Me.Harga = harga
        Me.Stok = stok
    End Sub
End Class

