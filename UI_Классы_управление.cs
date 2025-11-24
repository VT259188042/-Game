using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UI_Классы_управление : MonoBehaviour
{
    public Перечень_Классов класс;
    public Dropdown классDropdown;
    public Text выбранныйКласс;

    void Start()
    {
        классDropdown.ClearOptions();

        // Преобразуем массив в список
        List<string> списокКлассов = new List<string>(класс.Класс);

        // Добавляем в Dropdown
        классDropdown.AddOptions(списокКлассов);

        // Подписываемся на событие выбора
        классDropdown.onValueChanged.AddListener(ОбновитьВывод);
        // Инициализация
        ОбновитьВывод(0);
    }
    public void ОбновитьВывод(int индекс)
    {
        string выбранный = класс.Класс[индекс];
        выбранныйКласс.text = "Выбранный предмет: " + выбранный;
    }
}
