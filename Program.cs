using CustomListMethods;

var list = new CustomListMethods<int>();
list.Add(32);
list.Add(77);
list.AddRange(new[] { 30, 40 });
list.Insert(1, 77);
list.InsertRange(0, new[] { 1, 2 });

list.PrintAll();

list.Remove(77);
list.RemoveAt(0);
list.PrintAll();

list.Clear();
Console.WriteLine($"Count: {list.Count}, Capacity: {list.Capacity}");