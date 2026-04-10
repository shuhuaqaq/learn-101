Imports System.Collections.Generic
Imports System.IO

''' <summary>
''' 学生管理器 - 处理学生数据的增删改查操作
''' </summary>
Public Class StudentManager
    Private students As List(Of Student)
    Private filePath As String
    Private nextId As Integer
    
    ''' <summary>
    ''' 构造函数
    ''' </summary>
    Public Sub New(dataPath As String)
        Me.filePath = dataPath
        Me.students = New List(Of Student)()
        Me.nextId = 1
        LoadFromFile()
    End Sub
    
    ''' <summary>
    ''' 添加学生
    ''' </summary>
    Public Function AddStudent(name As String, age As Integer, classRoom As String,
                               chinese As Double, english As Double, science As Double) As Boolean
        Try
            If String.IsNullOrWhiteSpace(name) Then
                Throw New ArgumentException("姓名不能为空")
            End If
            
            If age < 5 Or age > 120 Then
                Throw New ArgumentException("年龄必须在5-120之间")
            End If
            
            If chinese < 0 Or chinese > 100 Or english < 0 Or english > 100 Or science < 0 Or science > 100 Then
                Throw New ArgumentException("成绩必须在0-100之间")
            End If
            
            Dim student = New Student(nextId, name, age, classRoom, chinese, english, science, 0)
            students.Add(student)
            nextId += 1
            SaveToFile()
            
            Return True
        Catch ex As ArgumentException
            Console.WriteLine("错误: " & ex.Message)
            Return False
        End Try
    End Function
    
    ''' <summary>
    ''' 删除学生
    ''' </summary>
    Public Function DeleteStudent(id As Integer) As Boolean
        Dim student = students.Find(Function(s) s.Id = id)
        
        If student Is Nothing Then
            Console.WriteLine("错误: 找不到ID为 " & id & " 的学生")
            Return False
        End If
        
        students.Remove(student)
        SaveToFile()
        Return True
    End Function
    
    ''' <summary>
    ''' 更新学生信息
    ''' </summary>
    Public Function UpdateStudent(id As Integer, name As String, age As Integer, classRoom As String,
                                  chinese As Double, english As Double, science As Double) As Boolean
        Dim student = students.Find(Function(s) s.Id = id)
        
        If student Is Nothing Then
            Console.WriteLine("错误: 找不到ID为 " & id & " 的学生")
            Return False
        End If
        
        Try
            student.Name = name
            student.Age = age
            student.ClassName = classRoom
            student.ChineseMath = chinese
            student.English = english
            student.Science = science
            SaveToFile()
            Return True
        Catch ex As Exception
            Console.WriteLine("错误: " & ex.Message)
            Return False
        End Try
    End Function
    
    ''' <summary>
    ''' 查询学生
    ''' </summary>
    Public Function GetStudent(id As Integer) As Student
        Return students.Find(Function(s) s.Id = id)
    End Function
    
    ''' <summary>
    ''' 获取所有学生
    ''' </summary>
    Public Function GetAllStudents() As List(Of Student)
        Return New List(Of Student)(students)
    End Function
    
    ''' <summary>
    ''' 按班级查询学生
    ''' </summary>
    Public Function GetStudentsByClass(className As String) As List(Of Student)
        Return students.FindAll(Function(s) s.ClassName = className)
    End Function
    
    ''' <summary>
    ''' 按成绩范围查询
    ''' </summary>
    Public Function GetStudentsByAverageScore(minScore As Double, maxScore As Double) As List(Of Student)
        Return students.FindAll(Function(s) s.CalculateAverage() >= minScore AndAlso 
                                           s.CalculateAverage() <= maxScore)
    End Function
    
    ''' <summary>
    ''' 获取学生总数
    ''' </summary>
    Public Function GetStudentCount() As Integer
        Return students.Count
    End Function
    
    ''' <summary>
    ''' 计算班级平均分
    ''' </summary>
    Public Function GetClassAverage(className As String) As Double
        Dim classStudents = GetStudentsByClass(className)
        
        If classStudents.Count = 0 Then
            Return 0
        End If
        
        Dim sum As Double = 0
        For Each student In classStudents
            sum += student.CalculateAverage()
        Next
        
        Return Math.Round(sum / classStudents.Count, 2)
    End Function
    
    ''' <summary>
    ''' 获取最高分的学生
    ''' </summary>
    Public Function GetTopStudent() As Student
        If students.Count = 0 Then
            Return Nothing
        End If
        
        Dim top = students(0)
        For Each student In students
            If student.CalculateAverage() > top.CalculateAverage() Then
                top = student
            End If
        Next
        
        Return top
    End Function
    
    ''' <summary>
    ''' 从文件加载数据
    ''' </summary>
    Private Sub LoadFromFile()
        Try
            If File.Exists(filePath) Then
                Dim lines = File.ReadAllLines(filePath)
                
                For Each line In lines
                    If Not String.IsNullOrWhiteSpace(line) Then
                        Dim studentObj As Student = Student.FromCSV(line)
                        If studentObj IsNot Nothing Then
                            students.Add(studentObj)
                            If studentObj.Id >= nextId Then
                                nextId = studentObj.Id + 1
                            End If
                        End If
                    End If
                Next
                
                Console.WriteLine("已加载 " & students.Count & " 条学生记录")
            End If
        Catch ex As Exception
            Console.WriteLine("加载文件出错: " & ex.Message)
        End Try
    End Sub
    
    ''' <summary>
    ''' 保存数据到文件
    ''' </summary>
    Public Sub SaveToFile()
        Try
            Dim lines As New List(Of String)
            
            For Each student In students
                lines.Add(student.ToCSV())
            Next
            
            File.WriteAllLines(filePath, lines)
        Catch ex As Exception
            Console.WriteLine("保存文件出错: " & ex.Message)
        End Try
    End Sub
    
    ''' <summary>
    ''' 清空所有数据
    ''' </summary>
    Public Sub Clear()
        students.Clear()
        nextId = 1
        SaveToFile()
    End Sub
End Class
