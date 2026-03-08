Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ListBox1.Items.Add(TextBox1.Text)
        Dim Count As Integer = 1
        Dim Name As String

        Do While Count <= 3
            Console.WriteLine("Enter Name")
            Name = Console.ReadLine()
            Console.WriteLine(Name)
            Count = Count + 1
        Loop
    End Sub
End Class
