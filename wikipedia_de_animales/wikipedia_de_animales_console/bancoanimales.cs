using System;
using System.Collections.Generic;

class BancoAnimales
{
    public static List<Animal> ObtenerLista()
    {
        return new List<Animal>
        {
            new Animal(
                "Axolote", 
                "México", 
                "Puede regenerar partes de su cuerpo, incluyendo extremidades, órganos y partes de su cerebro.",
                "    (o_o)    \n  <(*.*)>  <-- ¡Soy un Axolote!\n   \"\" \"\"", 
                "axolote.jpg"
            ),
            new Animal(
                "Pangolín", 
                "África y Asia", 
                "Es el único mamífero del mundo cubierto de escamas. Si se asusta, se enrolla como una bola perfecta.",
                "   _/*\\_     \n  ( o.o ) <===(¡Escamas listas!)\n   \"\" \"\"", 
                "pangolin.jpg"
            ),
            new Animal(
                "Cálao de casco", 
                "Sudeste Asiático", 
                "Su casquete en la cabeza es de queratina sólida y pesada, el cual usa para luchar en el aire con otros machos.",
                "   _v_     \n  (o.O) <-- ¡Mira mi gran pico!\n   /|\\ \n   \" \"", 
                "calao.jpg"
            ),
            new Animal(
                "Diablo de Tasmania", 
                "Australia (Tasmania)", 
                "Tiene una de las mordeduras más potentes del mundo en relación a su tamaño, capaz de triturar huesos.",
                "  /\\_/\\     \n ( o.o )  <-- ¡Grrr! Cuidado con mis dientes.\n  > ^ <", 
                "diablo.jpg"
            ),
            new Animal(
                "Geco satánico de cola de hoja", 
                "Madagascar", 
                "Su cuerpo imita a la perfección una hoja seca, incluso tiene muescas que parecen bordes podridos para camuflarse.",
                "   \\___\n  (o.o)  <-- ¿Me ves? Apuesto a que parezco una hoja.\n  /   \\_/\n /_/_/", 
                "geco.jpg"
            )
        };
    }
}
