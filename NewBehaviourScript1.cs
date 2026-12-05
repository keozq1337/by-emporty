using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroy : MonoBehaviour
{
    // Start вызываетс€ один раз перед первым обновлением кадра
    void Start()
    {
        // ”ничтожаем игровой объект, к которому прикреплен скрипт
        Destroy(gameObject);
    }

    // Update вызываетс€ каждый кадр
    void Update()
    {

    }
}

