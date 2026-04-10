''' <summary>
''' 学生类 - 表示一个学生对象
''' </summary>
Public Class Student
    Public Property Id As Integer
    Public Property Name As String
    Public Property Age As Integer
    Public Property ClassName As String
    Public Property ChineseMath As Double
    Public Property English As Double
    Public Property Science As Double
    
    ''' <summary>
    ''' 构造函数 - 创建新的学生对象
    ''' </summary>
    Public Sub New()
    End Sub
    
    ''' <summary>
    ''' 构造函数 - 使用参数初始化
    ''' </summary>
    Public Sub New(id As Integer, name As String, age As Integer, classRoom As String, 
                   chinese As Double, math As Double, english As Double, science As Double)
        Me.Id = id
        Me.Name = name
        Me.Age = age
        Me.ClassName = classRoom
        Me.ChineseMath = chinese
        Me.English = english
        Me.Science = science
    End Sub
    
    ''' <summary>
    ''' 计算平均分
    ''' </summary>
    Public Function CalculateAverage() As Double
        Return Math.Round((ChineseMath + English + Science) / 3, 2)
    End Function
    
    ''' <summary>
    ''' 获取等级
    ''' </summary>
    Public Function GetGrade() As String
        Dim avg = CalculateAverage()
        
        Select Case True
            Case avg >= 90
                Return "A (优秀)"
            Case avg >= 80
                Return "B (良好)"
            Case avg >= 70
                Return "C (及格)"
            Case Else
                Return "D (不及格)"
        End Select
    End Function
    
    ''' <summary>
    ''' 转换为CSV格式字符串
    ''' </summary>
    Public Function ToCSV() As String
        Return String.Format("{0},{1},{2},{3},{4},{5},{6},{7}",
            Id, Name, Age, ClassName, ChineseMath, English, Science, CalculateAverage())
    End Function
    
    ''' <summary>
    ''' 从CSV字符串创建Student对象
    ''' </summary>
    Public Shared Function FromCSV(csvLine As String) As Student
        Dim parts = csvLine.Split(","c)
        
        If parts.Length >= 8 Then
            Dim student = New Student()
            student.Id = Integer.Parse(parts(0))
            student.Name = parts(1)
            student.Age = Integer.Parse(parts(2))
            student.ClassName = parts(3)
            student.ChineseMath = Double.Parse(parts(4))
            student.English = Double.Parse(parts(5))
            student.Science = Double.Parse(parts(6))
            Return student
        End If
        
        Return Nothing
    End Function
    
    ''' <summary>
    ''' 显示学生信息
    ''' </summary>
    Public Sub Display()
        Console.WriteLine("ID: " & Id & " | 姓名: " & Name & " | 年龄: " & Age & " | 班级: " & ClassName)
        Console.WriteLine("  语文: " & ChineseMath & " | 英语: " & English & " | 科学: " & Science)
        Console.WriteLine("  平均分: " & CalculateAverage() & " | 等级: " & GetGrade())
    End Sub
End Class
