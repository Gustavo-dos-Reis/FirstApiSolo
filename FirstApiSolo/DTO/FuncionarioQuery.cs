namespace FirstApiSolo.DTO
{
    public class FuncionarioQuery
    {
        public string Nome { get; set; }

        public bool test()
        {
            return !string.IsNullOrWhiteSpace(Nome);
        }

        /*
         Eu devo colocar algum método que não permita valores nulos e espaços em branco

         */
    }
}
