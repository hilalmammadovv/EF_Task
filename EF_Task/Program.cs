//Generic

//Repository pattern
//UnitOfWork pattern
//-----------------------

//IGenericRepository<T>
//GenericRepository<T> : IGenericRepository < T >
//-----------------------


//UnitOfWork

//        Context

//               GenericRepository<Teacher> t1
//   			GenericRepository<Group>   g1
//   			GenericRepository<Student> s1
//		Save()


//UnitOfWork.Save();


//Repository pattern - database emeliyyatlarini koddan ayirmaq crude emeliiyatlarini bir yere yigmag ucun istifade olunur bu pattern istifade edilende kod daha temiz ve DRY (Don’t Repeat Yourself) prinsiplerine uygun olur 
//public interface IGenericRepository<T> where T : class
//{
//    IEnumerable<T> GetAll();
//    T GetById(int id);
//    void Add(T entity);
//    void Update(T entity);
//    void Delete(T entity);
//}

//Kodda da gorulduyu kimi her entity ucun ayrica repostiory yazinca bir Generic Repostiory istifade olnb

//Unit of Work Pattern - bu patternin rolu odu ki bir nece repository uzerinde emeliiyatlar birlesdirib bir soznen transaction kimi istifae etmey yeni ki butun repostiroyleri bir yerde idare edir

//using var uow = new UnitOfWork(new AppDbContext());

//uow.Teachers.Add(new Teacher { Name = "John" });
//uow.Students.Add(new Student { Name = "Alice" });

//uow.Save(); 

//Ustunnluyu odur ki kod daha oxunaqli olur hemcinin transaction temin olunur ya butun proses ugurla gedir yerine yetirilir ya da proses getmir
