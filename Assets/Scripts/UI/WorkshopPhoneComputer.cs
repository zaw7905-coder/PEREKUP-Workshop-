using UnityEngine;

public class WorkshopPhoneComputer : MonoBehaviour
{
    public void OpenPhone() => Debug.Log("Смартфон игрока: контакты, объявления, сообщения, календарь.");
    public void OpenComputer() => Debug.Log("Компьютер: каталог техники, финансы, заказы, база цен.");
    public void ManualSave() => FindObjectOfType<GameSaveSystem>()?.Save();
}