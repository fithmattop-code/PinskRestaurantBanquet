namespace PinskRestaurantBanquet.Data;

// Интерфейс описывает, что должен уметь любой репозиторий (хранилище)
public interface IRepository<T>
{
    List<T> GetAll();
    void Add(T item);
    void Update(T item);
    void Delete(Guid id);
    void SaveToFile(); // Метод для физической записи в файл
}       