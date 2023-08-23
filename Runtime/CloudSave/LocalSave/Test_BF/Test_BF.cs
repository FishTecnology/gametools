using UnityEngine;
using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
 
[Serializable]      // 表示该类可以被序列化
class Person
{
    private string name;
    [NonSerialized]  // 表示下面这个age字段不进行序列化
    private int age;

    public int Age => age;
   
    public Person() { }
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }
 
    public void SayHi()
    {
        Debug.LogFormat ("我是{0}, 今年{1}岁", name, age);
    }
}
 
 
public class Test_BF : MonoBehaviour {
 
    string filePath = Directory.GetCurrentDirectory() + "/binaryFile.txt";
 
    // Use this for initialization
    void Start () {
        List<Person> listPers = new List<Person> ();
        Person per1 = new Person ("张三", 18);
        Person per2 = new Person ("李四", 20);
        listPers.Add (per1);
        listPers.Add (per2);
        
        SerializeMethod (listPers);  // 序列化
        DeserializeMethod();  // 反序列化
        
        Debug.Log("Done ! ");
    }
    void SerializeMethod(List<Person> listPers)   // 二进制序列化
    {
        FileStream fs = new FileStream (filePath, FileMode.Create);
        BinaryFormatter bf = new BinaryFormatter ();
        bf.Serialize (fs, listPers);
        fs.Close ();
    }
    void DeserializeMethod()     // 二进制反序列化
    {
        FileStream fs = new FileStream (filePath, FileMode.Open);
        BinaryFormatter bf = new BinaryFormatter ();
        List<Person> list = bf.Deserialize (fs) as List<Person>;
 
        if (list != null) 
        {
            for (int i = 0; i < list.Count; i++)
            {
                list [i].SayHi ();
            }
        }
        fs.Close ();
    }
}