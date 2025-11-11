//numeros
//Texto

int verificarInteiro()
{
    //verificarinteiro
string entrada;
bool converteu;
int numero;
    do
    {
        Console.WriteLine("Digite um número: ");
        entrada = Console.ReadLine();
        converteu = int.TryParse(entrada, out numero);
    } while (!converteu);
    return numero;
}
 int valor1 = verificarInteiro();
 int valor2 = verificarInteiro();
int resultado = valor1 + valor2;
Console.WriteLine($"O resultado é {resultado}");

//Criar um método chamado verifica texto()
//retornar uma string
//Criar uma variavel bool estaVazia;
//Atribuir a essa variavel o string
//condição while --> string.IsNullOrWhiteSpace(Aqui dentro vai a entrada do usuário)
//Condiçõ While -->estaVazia = true