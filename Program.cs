public class Node{
    public object data;
    public Node link;
    public Node(){
        data = null;
        link = null;
    }
    public Node(object givendata){
        data = givendata;
        link = null;
    }
}
public class SinglyLinkedList{
    public Node header;
    public SinglyLinkedList(){
        header = new Node("Header");
    }
    public Node Find(object value){
        Node current = header;
        while (!current.data.Equals(value))
            current = current.link;
        return current;
    }
    public void Insert(object newdata, object afterdata)
    {
        Node current = Find(afterdata);
        Node newnode = new Node(newdata);
        newnode.link = current.link;
        current.link = newnode;
    }
    public Node FindPrev(object value)
    {
        Node current = header;
        while (!current.link.data.Equals(value))
            current = current.link;
        return current;
    }
    public void Remove(object givendata)
    {
        Node current = FindPrev(givendata);
        if(current.link!=null)
            current.link = current.link.link;
    }
    public void Print()
    {
        Node current = header;
        while (current.link!=null){
            current = current.link;
            Console.WriteLine(current.data);
        }
    }
    public int Count()
    {
        int count = 0;
        Node current = header;
        do
        {
            current = current.link;
            count++;
        }while(current.link!= null);
        return count;
    }
    public int Sum()
    {
        return 0;
    }
    public static bool CheckPythagoreTriplet(int a, int b, int c)
    {
        int max = Math.Max(Math.Max(a, b), c);
        return max*max == (a*a+b*b+c*c-max*max);
    }
    public void PythagoreTriplet(){
        for (Node a = header.link; a != null; a=a.link){
            for (Node b = a.link; b!= null;b=b.link){
                for (Node c = b.link; c!= null;c=c.link){
                    int x = int.Parse(a.data.ToString());
                    int y = int.Parse(b.data.ToString());
                    int z = int.Parse(c.data.ToString());
                    if (CheckPythagoreTriplet(x,y,z)){
                        Console.WriteLine($"{x},{y},{z}");
                        return;
                    }
                }
            }
        }
    }
    public void Reverse()
    {
        
    }
    public void Sort()
    {
        
    }
}
//Cài đặt lớp DoubleLinkedList với các yêu cầu
//tương tự như SinglyLinkedList
public class Program
{
static void Main(string[] args)
  {
    SinglyLinkedList list = new SinglyLinkedList();
    list.Insert("5", "Header");
    list.Insert("3", "5");
    list.Insert("20", "3");
    list.Insert("4", "20");
    list.Print();
    Console.WriteLine($"Count: {list.Count()}");
    Console.WriteLine("===");
    /*list.Remove("15");
    list.Print();
    Console.WriteLine($"Count: {list.Count()}");*/
    list.PythagoreTriplet();

  }
}