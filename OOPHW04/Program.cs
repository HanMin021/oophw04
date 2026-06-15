public class Chair
{
    private material
    private string color
    private int numberOfLegs

    public Chair(string material, string color, int numberOfLegs)
        {
            this.material = material;
            this.color = color;
            this.numberOfLegs = numberOfLegs;
        }
}

public class ListChair
{
    private List<chair> chairlist; 
    {
        chairList = new List<Chair>();
    }
        }
        // Method to add a chair to the list
        public void AddChair(Chair chair)
        {
            chairList.Add(chair);
        }
}

public class Table
{
    private string material
    private string color
    private int numberOfLegs

    public table (string material, string color, int number of numberOfLegs)
    {
        this.material=material;
        this.color=color;
        this.numberOfLegs=numberOfLegs;
    }
}

public class ListTable
{
    private List<Table> tableList;
    public ListTable()
    {
        tableList = new List<Table>();
    }
    public void AddTable(Table table)
    {
        tableList.Add(table);
    }
}

public class TV
{
    private string brand;
    private int screenSize;  
    private bool isSmart;

    publicTV(string brand, int screenSize, bool isSmart)
    {
        this.brand = brand;
        this.screenSize = screenSize;
        this.isSmart = isSmart;
    }
}

public class ListTV
{
    private List<TV> tvList;
    public ListTV()
    {
        tvList = new List<TV>();
    }
    public void AddTV(TV tv)
    {
        tvList.Add(tv);
    }
}

public class Speakers
{
    private string brand;
    private int wattage;
    private bool isWireless;
    public Speakers(string brand, int wattage, bool isWireless)

{this.brand= brand
this.wattage = wattage
this.isWireless= isWireless

}
}

public class ListSpeaker
{
    private List<Speakers> speakerList;
    public ListSpeaker()
    {speakerList = new List<Speakers>();
    }
    public void AddSpeaker(Speakers speaker)
    {speakerList.Add(speaker);
    }
}

public class Student
{
    private int id
    private string name

    public Student(int id, string name)

    {
        this.id=id
        this.name=name
    }
}

public class Lecturer
{
    private string employeeid
    private string subject

    public Lecturer(string  employeeid, string subject)
    [
        this.employeeid= employeeid;
        this.subject=subject;
    ]
}

public class Class
{
    private string classname
    private int students

    public class (string classname, int students)
    {
        this.classname= classname;
        this.students = students;
    }
}

public class Light
{
    private string brand;
    private int wattage;

    public light (string brand, int wattage)

    {
        this. brand = brand;
        this. wattage= wattage;
    }
}

public class Lights
{
    private list<Lights> = lightlist;
    public Lights()
    {
        lightlist= new List <light>();
    }
    public void Addlight(Light light)
    {
        lightList.Add(light);
    }
}