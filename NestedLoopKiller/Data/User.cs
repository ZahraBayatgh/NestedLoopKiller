namespace NestedLoopKiller.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
    }

}
