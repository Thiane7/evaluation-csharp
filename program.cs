using System;
using System.Collections.Generic;
using System.Linq;

namespace EvaluationCSharp
{
    class Categorie
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public Categorie(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        public override string ToString()
        {
            return $"{Id} - {Libelle}";
        }
    }

    class Produit
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public double Prix { get; set; }
        public int QteStock { get; set; }
        public Categorie Categorie { get; set; }

        public double MontantStock
        {
            get { return Prix * QteStock; }
        }

        public Produit(int id, string libelle, double prix, int qteStock, Categorie categorie)
        {
            Id = id;
            Libelle = libelle;
            Prix = prix;
            QteStock = qteStock;
            Categorie = categorie;
        }

        public override string ToString()
        {
            return $"{Id} | {Libelle} | Prix: {Prix} | Stock: {QteStock} | Catégorie: {Categorie.Libelle} | Montant Stock: {MontantStock}";
        }
    }

    class Program
    {
        static List<Categorie> categories = new List<Categorie>();
        static List<Produit> produits = new List<Produit>();

        static void Main(string[] args)
        {
            int choix;
            do
            {
                Console.WriteLine("\n===== MENU PRINCIPAL =====");
                Console.WriteLine("1. Ajouter Catégorie");
                Console.WriteLine("2. Lister Catégories");
                Console.WriteLine("3. Ajouter Produit");
                Console.WriteLine("4. Lister Produits");
                Console.WriteLine("5. Lister Produits par Catégorie");
                Console.WriteLine("6. Produit le plus cher");
                Console.WriteLine("7. Quitter");
                Console.Write("Choix : ");

                if (!int.TryParse(Console.ReadLine(), out choix)) choix = 0;

                switch (choix)
                {
                    case 1:
                        AjouterCategorie();
                        break;
                    case 2:
                        ListerCategories();
                        break;
                    case 3:
                        AjouterProduit();
                        break;
                    case 4:
                        ListerProduits();
                        break;
                    case 5:
                        ListerProduitsParCategorie();
                        break;
                    case 6:
                        ProduitLePlusCher();
                        break;
                    case 7:
                        Console.WriteLine("Au revoir !");
                        break;
                    default:
                        Console.WriteLine("Choix invalide !");
                        break;
                }
            } while (choix != 7);
        }

        static void AjouterCategorie()
        {
            Console.Write("ID Catégorie : ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Libellé Catégorie : ");
            string libelle = Console.ReadLine();

            categories.Add(new Categorie(id, libelle));
            Console.WriteLine("Catégorie ajoutée !");
        }

        static void ListerCategories()
        {
            Console.WriteLine("\n--- Liste des Catégories ---");
            if (categories.Count == 0)
                Console.WriteLine("Aucune catégorie.");
            else
                categories.ForEach(c => Console.WriteLine(c));
        }

        static void AjouterProduit()
        {
            if (categories.Count == 0)
            {
                Console.WriteLine("Ajoutez d'abord une catégorie !");
                return;
            }

            Console.Write("ID Produit : ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Libellé Produit : ");
            string libelle = Console.ReadLine();
            Console.Write("Prix : ");
            double prix = double.Parse(Console.ReadLine());
            Console.Write("Quantité en stock : ");
            int qte = int.Parse(Console.ReadLine());

            Console.WriteLine("\n--- Choisissez une Catégorie ---");
            ListerCategories();
            Console.Write("ID Catégorie : ");
            int idCat = int.Parse(Console.ReadLine());

            Categorie categorie = categories.FirstOrDefault(c => c.Id == idCat);
            if (categorie == null)
            {
                Console.WriteLine("Catégorie introuvable !");
                return;
            }

            produits.Add(new Produit(id, libelle, prix, qte, categorie));
            Console.WriteLine("Produit ajouté !");
        }

        static void ListerProduits()
        {
            Console.WriteLine("\n--- Liste des Produits ---");
            if (produits.Count == 0)
                Console.WriteLine("Aucun produit.");
            else
                produits.ForEach(p => Console.WriteLine(p));
        }

        static void ListerProduitsParCategorie()
        {
            if (categories.Count == 0)
            {
                Console.WriteLine("Aucune catégorie !");
                return;
            }

            Console.WriteLine("\n--- Choisissez une Catégorie ---");
            ListerCategories();
            Console.Write("ID Catégorie : ");
            int idCat = int.Parse(Console.ReadLine());

            var liste = produits.Where(p => p.Categorie.Id == idCat).ToList();

            Console.WriteLine($"\nProduits de la catégorie {categories.FirstOrDefault(c => c.Id == idCat)?.Libelle ?? "Inconnue"} :");
            if (liste.Count == 0)
                Console.WriteLine("Aucun produit dans cette catégorie.");
            else
                liste.ForEach(p => Console.WriteLine(p));
        }

        static void ProduitLePlusCher()
        {
            if (produits.Count == 0)
            {
                Console.WriteLine("Aucun produit !");
                return;
            }

            var max = produits.OrderByDescending(p => p.Prix).First();
            Console.WriteLine("\n--- Produit le plus cher ---");
            Console.WriteLine(max);
        }
    }
}
