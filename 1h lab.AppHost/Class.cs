public class Jerboa
{
    public string Name { get; set; }
    public string Colour { get; set; }
    public int Weight { get; set; }
    public int Lenght { get; set; }
    public int countOfTouches { get; set; }

    public int Id { get; set; }


    // стоит ли создавать пустыню с тушканчиками изначально пустой?
    private List<Jerboa> desert = new List<Jerboa>();
    //уникальное айди для каждого, по нему происходит обращение
    private int _nextId = 1;
    // защищенное колво троганий
    private int _countOfTouches = 0;


    //создание
    public void Add_Jerboa(Jerboa jerboa)
    {
        jerboa.Id = ++_nextId;
        desert.Add(jerboa);
    }


    //удаление
    public void Remove_Jerboa(Jerboa jerboa)
    {
        desert.Remove(jerboa);
    }

    //чтение
    public List<Jerboa> GetAllJerboas()
    {
        return new List<Jerboa>(desert);
    }
    public Jerboa GetJerboaById(int id)
    {
        return desert.FirstOrDefault(s => s.Id == id);
    }

    //изменение
    public bool UpdateJerboa(Jerboa updatedJerboa)
    {
        var JerboaToUpdate = desert.FirstOrDefault(s => s.Id == updatedJerboa.Id);
        if (JerboaToUpdate != null)
        {
            JerboaToUpdate.Name = updatedJerboa.Name;
            JerboaToUpdate.Colour = updatedJerboa.Colour;
            JerboaToUpdate.Weight = updatedJerboa.Weight;
            JerboaToUpdate.Lenght = updatedJerboa.Lenght;
            return true;
        }
        return false;
    }

    //размножение
    private Random _random = new Random();
    public Jerboa BreedJerboas(int jr1, int jr2, string name)
    {
        Jerboa JR1 = desert.FirstOrDefault(s => s.Id == jr1);
        Jerboa JR2 = desert.FirstOrDefault(s => s.Id == jr2);
        if (JR1 == null || JR2 == null)
        {
            throw new ArgumentException("один или оба родителя не найдены");
            
        }

        Jerboa baby = new Jerboa
        {
            Id = _nextId++,
            Name = name,
            Colour = _random.Next(2) == 0 ? JR1.Colour : JR2.Colour,
            Weight = (JR1.Weight + JR2.Weight) / 2,
            Lenght = (JR1.Lenght + JR2.Lenght) / 2
        };
        desert.Add(baby);
        return baby;
    }

    //помацать
    public int TouchJerboa(int jrbId)
    {
        Jerboa jr = desert.FirstOrDefault(s => s.Id == jrbId);
        if (jr == null)
        {
            throw new ArgumentException("тушканчик не найден");
        }
        jr.countOfTouches++;
        return jr.countOfTouches;

    }

}