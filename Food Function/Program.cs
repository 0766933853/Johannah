namespace Food_Function
{
    internal class FoodTrackor
    {
      //Properties
      public string Name { get; set; }
        public string Category { get; set; }
        public double Calories { get; set; }
        public string Proteins { get; set; }
        public string Carbohydrates { get; set; }
        public string Fats { get; set; }

        //Constructor
        public FoodTrackor(string name,string category,double calories,string proteins,string carbohydrates,string fats) 
        {
            Name = name;
            Category = category;
            Calories = calories;
            Proteins = proteins;
            Carbohydrates = carbohydrates;
            Fats = fats;
    }
        //Method of details
        public void Details() 
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Category: {Category}");
            Console.WriteLine($"Calories: {Calories} kcal");
            Console.WriteLine($"Proteins: {Proteins}");
            Console.WriteLine($"Carbohydrates: {Carbohydrates}");
            Console.WriteLine($"Fats: {Fats}");
        }
          

        static void Main(string[] args)
        {
            Console.WriteLine("======Choose the option======");
            Console.WriteLine("1.Add Food");
            Console.WriteLine("2.Track calorie");
            Console.WriteLine(".Exit");

            int Options=Convert.ToInt32( Console.ReadLine() );  

            switch (Options)
            {
                case 1:
                    Console.WriteLine("1.Add Food");
                    Console.WriteLine("");
                    Console.WriteLine("======Choose Food======");
                    Console.WriteLine("-----Food menu-----");
                    Console.WriteLine("1.Pap & Vors");
                    Console.WriteLine("2.Pap & Fish");
                    Console.WriteLine("3.Rice & Beef Stew ");
                    Console.WriteLine("4.Fries & Chicken");
                    Console.WriteLine("5.Fruit Salad");
                    Console.WriteLine("6.Vegetable salad");

                    int FoodMenuOptions = Convert.ToInt32( Console.ReadLine() ) ;

                    switch (FoodMenuOptions)
                    {
                        case 1:
                            Console.WriteLine("1.Pap & Vors");
                            break;
                            case 2:
                            Console.WriteLine("2.Pap & Fish");
                            break;
                            case 3:
                            Console.WriteLine("3.Rice & Beef Stew");
                            break;
                            case 4:
                            Console.WriteLine("4.Fries & Chicken"); 
                            break;
                            case 5:
                            Console.WriteLine("5.Fruit Salad");
                            break;
                            case 6:
                            Console.WriteLine("6.Vegetable salad");
                            break;

                            default:
                            Console.WriteLine("invalid Food Option.Press any key, to return");
                            Console.ReadKey();
                            break;


                    }
                        break;
                    case 2:
                    Console.WriteLine("2.Track Calorie");
                    Console.WriteLine("");
                    Console.WriteLine("======Choose options======");
                    Console.WriteLine("1.Pap & Vors");
                    Console.WriteLine("2.Pap & Fish");
                    Console.WriteLine("3.Rice & Beef Stew");
                    Console.WriteLine("4.Fries & Chicken");
                    Console.WriteLine("5.Fruit Salad");
                    Console.WriteLine("6.Vegetable salad");

                    int FoodTrackCalorieOptions = Convert.ToInt32(Console.ReadLine());

                    switch (FoodTrackCalorieOptions)
                    {
                        case 1:
                            Console.WriteLine("1.Pap & Vors");
                            double PapVorsCalories = 558;
                            Console.WriteLine($"Pap & Vors Calories: {PapVorsCalories} kcal");
                            break;
                        case 2:
                            Console.WriteLine("2.Pap & Fish");
                            double PapFishCalories = 529;
                            Console.WriteLine($"Pap & Fish Calories: {PapFishCalories} kcal.There are too many calories in the food,you will get fat!!!");

                            break;
                        case 3:
                            Console.WriteLine("3.Rice & Beef Stew");
                            double RiceBeefStewCalories = 208.5;
                            break;
                        case 4:
                            Console.WriteLine("4.Fries & Chicken");
                            double FriesChickenCalories = 605;
                            break;
                        case 5:
                            Console.WriteLine("5.Fruit Salad");
                            double FruitSaladCalories = 57;
                            break;
                        case 6:
                            Console.WriteLine("6.Vegetable salad");
                            double VegetableSaladCalories = 40;
                            break;

                        default:
                            Console.WriteLine("invalid Food Option.Press any key, to return");
                            Console.ReadKey();
                            break;
                    }





                    
                    break;
                    case 3:
                    Console.WriteLine("3.Exit");
                    break;
              
                default:
                    Console.WriteLine("invalid option.Press any key to return");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
