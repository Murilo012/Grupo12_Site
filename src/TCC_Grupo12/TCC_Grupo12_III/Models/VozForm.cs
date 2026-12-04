using System.ComponentModel.DataAnnotations;

namespace TCC_Grupo12_III.Models;

public class VozForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título do conteúdo.")]
    [StringLength(200, ErrorMessage = "O título pode ter no máximo 200 caracteres.")]
    public string Titulo { get; set; } = "";

    [Required(ErrorMessage = "Selecione uma categoria.")]
    [StringLength(50)]
    public string Categoria { get; set; } = "Educação ambiental";

    [StringLength(120, ErrorMessage = "O nome do autor pode ter no máximo 120 caracteres.")]
    public string Autor { get; set; } = "";

    [Required(ErrorMessage = "Informe uma apresentação breve.")]
    [StringLength(1000, ErrorMessage = "A apresentação pode ter no máximo 1000 caracteres.")]
    public string Resumo { get; set; } = "";

    [Required(ErrorMessage = "Informe o conteúdo completo.")]
    [StringLength(20000, ErrorMessage = "O conteúdo pode ter no máximo 20000 caracteres.")]
    public string Conteudo { get; set; } = "";

    [Required(ErrorMessage = "Informe ao menos uma fonte consultada.")]
    [StringLength(2000, ErrorMessage = "As referências podem ter no máximo 2000 caracteres.")]
    public string Referencias { get; set; } = "";

    public bool PublicarAgora { get; set; } = true;
}
