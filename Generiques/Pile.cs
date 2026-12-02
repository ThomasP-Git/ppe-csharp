class Pile<T>
{
    List<T> pile = new List<T>();

    public int Nombre => pile.Count;
    public string Afficher() => string.Join(", ",pile);
    public void Empiler(T element)
    {
        pile.Add(element);
    }        

    public T Depiler()
    {
        if(pile.Count <= 0)
        {
            throw new InvalidOperationException("La pile est vide");
        }
        T dernier = pile[pile.Count - 1];
        pile.RemoveAt(pile.Count - 1);
        return dernier;
    }

    public T Sommet()
    {
        if(pile.Count <= 0)
        {
            throw new InvalidOperationException("La pile est vide");
        }
        return pile[pile.Count - 1];
    }

}
