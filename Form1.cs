using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCadastro
{
    public partial class Form1 : Form
    {
        List<Pessoa> pessoas; // Estanciando a Lista pegando a Classe Pessoa Com os seus atributos.
        
        public Form1()
        {
            InitializeComponent(); // Aqui estamos inicializando 

            pessoas = new List<Pessoa>(); // Chamando a Lista Pessoas para iniciar 
            CmbBoxEstadocivil.Items.Add("Casado(a)");
            CmbBoxEstadocivil.Items.Add("Solteiro(a)");
            CmbBoxEstadocivil.Items.Add("Viuvo(a)");
            CmbBoxEstadocivil.Items.Add("Duvorciado(a)");

            CmbBoxEstadocivil.SelectedIndex = 2; // Vai aparecer o solteiro na aplicação 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e) 
        {
            int index = -1;

            foreach (Pessoa pessoa in pessoas) 
            {
                if (pessoa.Nome == txtBoxNome.Text) // Se o nome já estiver cadastro 
                {
                    index = pessoas.IndexOf(pessoa); // No nosso index irá mostrar o nome que já foi cadastrado, não irá permitir um novo cadastro.
                }
            }

            if (txtBoxNome.Text == "") // Se o campo nome não for preenchido ou estiver vazio 
            {
                MessageBox.Show("Preencha o campo nome."); // Mostrará essa mensagem de aviso para para que o usuário preencha o seu nome.
                txtBoxNome.Focus(); // Encaminhará direto para o campo nome para que o usuário não fique perdido procurando.
                return; // Retorna para o início do método, não permitindo que o código abaixo seja executado.
            }

            if (maskedTextBoxTelefone.Text == "(  )      -")
            {
                MessageBox.Show("Preencha o campo telefone.");// Mostrará essa mensagem de aviso para que o usuário preencha o seu telefone.
                maskedTextBoxTelefone.Focus(); // Encaminhará direto para o campo telefone para que o usuário não fique perdido procurando.
                return; // Retorna para o início do método, não permitindo que o código abaixo seja executado.
            }

            char sexo; // Variável para armazenar o sexo selecionado

            if (radioButtonMasculino.Checked) // Se o botão masculino estiver selecionado
            {
                sexo = 'M'; // Atribui 'M' para masculino
            }
            else if (radioButtonFeminino.Checked) // Se o botão feminino estiver selecionado
            {
                sexo = 'F'; // Atribui 'F' para feminino
            }
            else // Se nenhum botão de sexo estiver selecionado
            { 
               sexo = 'O'; // Atribui 'O' para outro  
                             
            }

            Pessoa p = new Pessoa(txtBoxNome.Text, DateTimeDataNascimento.Text, CmbBoxEstadocivil.SelectedItem.ToString(), maskedTextBoxTelefone.Text,
                checkBoxPossuiCasaPropria.Checked, checkBoxPossuiVeiculo.Checked, sexo); // Instanciando uma pessoa a partir de um contrutor.
            
            if (index <0) // Se o index for menor que 0, significa que o nome não está cadastrado
            {
                pessoas.Add(p); // Adiciona a nova pessoa à lista de pessoas
               MessageBox.Show("Cadastro realizado com sucesso!"); // Mensagem de sucesso ao cadastrar
            }
            else // Se o index for maior ou igual a 0, significa que o nome já está cadastrado
            {
                pessoas[index] = p; // Atualiza a pessoa existente na lista com os novos dados
                MessageBox.Show("Cadastro atualizado com sucesso!"); // Mensagem de sucesso ao atualizar
            }

            buttonLimpar_Click(buttonLimpar, EventArgs.Empty); // Limpa os campos do formulário após o cadastro ou atualização

            Listar(); // Chama o método Listar para atualizar a lista exibida na interface
        }


        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int indice =  Lista.SelectedIndex;
            pessoas.RemoveAt(indice);
            Listar();
        }

        private void buttonLimpar_Click(object sender, EventArgs e)
        {
            txtBoxNome.Text = ""; // Limpa o campo de texto Nome
            DateTimeDataNascimento.Text = ""; // Limpa o campo de data de nascimento
            CmbBoxEstadocivil.SelectedIndex = 0; // Reseta o índice do ComboBox de estado civil para o primeiro item
            maskedTextBoxTelefone.Text = ""; // Limpa o campo de telefone
            checkBoxPossuiCasaPropria.Checked = false; // Desmarca a checkbox de casa própria
            checkBoxPossuiVeiculo.Checked = false; // Desmarca a checkbox de veículo
            radioButtonMasculino.Checked = true; // Marca o botão de rádio masculino como selecionado
            radioButtonFeminino.Checked = false; // Desmarca o botão de rádio feminino
            radioButtonOutro.Checked = false; // Desmarca o botão de rádio outro
            txtBoxNome.Focus(); // Foca no campo de texto Nome para facilitar a entrada de dados

        }

        private void Listar()
        {
            Lista.Items.Clear();

            foreach (Pessoa p in pessoas) //  A cada passagem na classe Pessoa na lista pessoas 
            {
                Lista.Items.Add(p.Nome); // Irá mostrar apenas o nome na lista 
            }
        }

        private void Lista_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            
            int indice = Lista.SelectedIndex;
            Pessoa p = pessoas[indice];

            txtBoxNome.Text = p.Nome;
            DateTimeDataNascimento.Text = p.DataNascimento;
            CmbBoxEstadocivil.SelectedItem = p.EstadoCivil;
            maskedTextBoxTelefone.Text = p.Telefone;
            checkBoxPossuiCasaPropria.Checked = p.CasaPropria;
            checkBoxPossuiVeiculo.Checked = p.Veiculo;

            switch (p.Sexo) 
            {
                case 'M':
                    radioButtonMasculino.Checked = true;
                 break;
                case 'F':
                    radioButtonFeminino.Checked = true;
                    break;
                default:
                    radioButtonOutro.Checked = true;
                    break;
            }





        }
    }
}
