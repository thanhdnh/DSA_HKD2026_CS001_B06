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
}
public class Program
{
static void Main(string[] args)
  {
    SinglyLinkedList list = new SinglyLinkedList();
    list.Insert("5", "Header");
    list.Insert("15", "5");
    list.Insert("20", "15");
    list.Print();
    Console.WriteLine("===");
    list.Remove("15");
    list.Print();
  }
}