using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCadastro
{
    internal class Pessoa // Classe Pessoa 
    {
        //Atributos
        public string Nome { get; set;}

        public  string DataNascimento { get; set;}

        public string EstadoCivil { get; set;}

        public string Telefone { get; set; }

        public bool CasaPropria { get; set; }

        public bool Veiculo { get; set; }

        public char Sexo {  get; set; }

       public Pessoa(string nome, string dataNascimento, string estadoCivil, string telefone, bool casaPropria, 
           bool veiculo, char sexo)// isso é um contrutor 
        {
            Nome = nome;
            DataNascimento = dataNascimento;
            EstadoCivil = estadoCivil;
            Telefone = telefone;
            CasaPropria = casaPropria;
            Veiculo = veiculo;
            Sexo = sexo;
        }
    }
}
