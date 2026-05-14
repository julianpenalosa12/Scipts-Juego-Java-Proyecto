using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HerramientaObjetoLv4Rt3 : ObjetoInteractuableLv4Rt3
{
     public ControlLv4Reto3 control;

    public enum TipoHerramienta
    {
        Horca,
        Martillo,
        Espada
    }

    public TipoHerramienta tipo;

    public override void Interactuar()
    {        
        if(tipo == TipoHerramienta.Horca)
            control.AgregarHerramienta(new HorcaLv4Rt3());

        else if(tipo == TipoHerramienta.Martillo)
            control.AgregarHerramienta(new MartilloLv4Rt3());

        else if(tipo == TipoHerramienta.Espada)
            control.AgregarHerramienta(new EspadaLv4Rt3());

            control.RegistrarAccion();

        gameObject.SetActive(false);
    }
}
