using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int ancho, alto;
    [SerializeField] private Tile casilla;
    [SerializeField] private Transform _cam;

    private void Start()
    {
        GenerateGrid();
    }
    void GenerateGrid()
    {

        for (int i = 0; i < ancho; i++)
        { 
          for(int j = 0; j < alto; j++)
          {
                var crearCasilla = Instantiate(casilla, new Vector3(i, j), Quaternion.identity);
                crearCasilla.name = $"Tile {i} {j}";

                var isOffset = (i%2==0 && j%2!=0) || (i%2!=0 && j%2==0);
                crearCasilla.Init(isOffset);
          }

        }

        _cam.transform.position = new Vector3((float)ancho / 2 - 0.5f, (float)alto / 2 - 0.5f, -10);
    }
}
