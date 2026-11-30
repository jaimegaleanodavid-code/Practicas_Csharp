using System;

class Animal
{
    public string Nombre { get; set; }
    public string Origen { get; set; }
    public string DatoCurioso { get; set; }
    public string ArteAscii { get; set; }  // Nueva propiedad para el dibujo
    public string RutaImagen { get; set; } // Nueva propiedad para la foto real

    // Constructor actualizado
    public Animal(string nombre, string origen, string datoCurioso, string arteAscii, string rutaImagen)
    {
        Nombre = nombre;
        Origen = origen;
        DatoCurioso = datoCurioso;
        ArteAscii = arteAscii;
        RutaImagen = rutaImagen;
    }
}

// // Mamíferos extraños
// • Saiga (Saiga tatarica) – Antílope con una nariz parecida a una trompa.
// • Almiquí de Cuba (Solendon cubanus) – Pequeño mamífero nocturno con saliva venenosa.
// • Okapi (Okapia johnstoni) – Pariente de la jirafa pero con patas de cebra.
// • Vaquita marina (Phocoena sinus) – La cetácea más pequeña y amenazada del mundo.
// • Tapir de Baird (Tapirus bairdii) – Gran mamífero con una pequeña probóscide.
// • Ciervo ratón de Java (Tragulus javanicus) – El ungulado más pequeño del mundo.
// • Babirusa (Babyrousa) – Cerdo salvaje con colmillos que perforan su propio cráneo.
// • Ili Pika (Ochotona iliensis) – Conocido como el "conejo mágico" de las montañas chinas.
// • Sifaca de Coquerel (Propithecus coquereli) – Lémur que se desplaza saltando de lado.
// • Rinoceronte de Java (Rhinoceros sondaicus) – Quedan menos de 80 ejemplares en el mundo.
// Aves peculiares
// • Kakapo (Strigops habroptilus) – El único loro del mundo que no vuela y es nocturno.
// • Ibis gigante (Thaumatibis gigantea) – Ave zancuda sumamente rara del sudeste asiático.
// • Águila monera (Pithecophaga jefferyi) – Una de las águilas más grandes y poderosas, caza monos.
// • Cóndor de California (Gymnogyps californianus) – Ave gigante rescatada al borde de la extinción.
// • Paíño de Guadalupe (Oceanodroma macrodactyla) – Pequeña ave marina críticamente amenazada.
// • Cálao de las Sulu (Anthracoceros montani) – Ave con un pico masivo endémica de Filipinas.
// • Silbador de la isla de San Benedicto (Salpinctes obsoletus exsul) – Subespecie de ave canora en peligro crítico.
// • Paloma de Ceilán (Columba torringtoniae) – Ave de los bosques húmedos de Sri Lanka.
// • Malcoha de cara roja (Phaenicophaeus pyrrhocephalus) – Ave con una llamativa máscara roja natural.
// • Monarca de la isla de Biak (Monarcha brehmii) – Pequeño pájaro atrapamoscas de Indonesia.
// Reptiles y Anfibios insólitos
// • Gavial del Ganges (Gavialis gangeticus) – Cocodrilo con un hocico extremadamente delgado y largo.
// • Tortuga de caja de Zhou (Cuora zhoui) – Una de las tortugas más raras y enigmáticas del mundo.
// • Rana de San Antonio (Hyla arborea) – Aunque común antes, algunas subespecies locales están al límite.
// • Salamandra gigante de China (Andrias davidianus) – El anfibio más grande del mundo (parece un monstruo de río).
// • Camaleón de Tarzán (Calumma tarzan) – Descubierto recientemente en Madagascar.
// • Iguana de bandas de Fiyi (Brachylophus fasciatus) – Iguana de un color verde brillante espectacular.
// • Tortuga de Swinhoe (Rafetus swinhoei) – Tortuga gigante de caparazón blando (quedan poquísimas).
// • Rana purpúrea de la India (Nasikabatrachus sahyadrensis) – Pasa casi todo el año bajo tierra y parece una masa inflada.
// • Cocodrilo del Orinoco (Crocodylus intermedius) – Uno de los mayores depredadores de América, en peligro crítico.
// • Serpiente de cascabel de la isla Santa Catalina (Crotalus catalinensis) – Cascabel que perdió la capacidad de hacer ruido.
// Criaturas Marinas y Peces raros
// • Pez sierra común (Pristis pristis) – Raya con un hocico en forma de sierra gigante.
// • Tiburón ángel (Squatina squatina) – Tiburón plano que parece una raya y se camufla en la arena.
// • Esturión común (Acipenser sturio) – Pez prehistórico cuyas huevas se usan para el caviar.
// • Celacanto de Comores (Latimeria chalumnae) – "Fósil viviente" que se creía extinto desde los dinosaurios.
// • Caballito de mar de la isla de Lord Howe (Hippocampus) – Micro-especie marina amenazada.
// • Mantarraya gigante (Mobula birostris) – Gigante marino afectado por la pesca accidental.
// • Pez napoleón (Cheilinus undulatus) – Enorme pez de arrecife con una protuberancia en la frente.
// • Carpa gigante del Mekong (Catlocarpio siamensis) – Una de las carpas más grandes del planeta.
// • Mero de Varsovia (Hyporthodus nigritus) – Pez de aguas profundas críticamente amenazado.
// • Tortuga laúd (Dermochelys coriacea) – La tortuga marina más grande del mundo, amenazada por los plásticos.
// Insectos e Invertebrados fascinantes
// • Escarabajo Hércules de Trinidad (Dynastes hercules) – Subespecies locales amenazadas por la pérdida de selva.
// • Insecto palo de la isla de Lord Howe (Dryococelus australis) – Llamado "la langosta de tierra", se creía extinto y reapareció.
// • Mariposa ala de pájaro de la reina Alexandra (Ornithoptera alexandrae) – La mariposa más grande del mundo.
// • Abeja gigante de Wallace (Megachile pluto) – La abeja más grande del mundo, redescubierta hace poco en Indonesia.
// • Cangrejo de río de Tasmania (Astacopsis gouldi) – El cangrejo de agua dulce más grande del mundo.
// • Caracol terrestre de la isla de la Ascensión (Pseudocampylaea) – Molusco microscópico al borde de la desaparición.
// • Araña de tela de embudo de Sídney (Atrax robustus) – Aunque famosa, sus hábitats específicos sufren gran presión.
// • Tarántula azul de la India (Poecilotheria metallica) – Tarántula con un color azul metálico impresionante y amenazada por el comercio ilegal.
// • Saltamontes gigante de Nueva Zelanda / Weta (Deinacrida) – Insecto gigante que ocupa el nicho ecológico de los ratones.
// • Mariposa monarca (Migración americana) – Aunque hay muchas criadas, su espectacular migración natural está en riesgo crítico.
