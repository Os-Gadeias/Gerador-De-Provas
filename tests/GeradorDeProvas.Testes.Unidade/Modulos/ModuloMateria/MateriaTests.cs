using GeradorDeProvas.Dominio.Modulos.ModuloDisciplina;
using GeradorDeProvas.Dominio.Modulos.ModuloMateria;

namespace GeradorDeProvas.Testes.Unidade.Modulos.ModuloMateria;

[TestClass]
public sealed class MateriaTests
{
    [TestMethod]
    public void Validar_SemNome_DeveRetornar_ErrosCorrespondente()
    {
        // Arranjo
        Disciplina disciplina = new Disciplina("Matematica");

        Materia materia = new Materia(string.Empty, 5, disciplina);
        // Ação
        List<string> erros = materia.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual("O campo \"Nome\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_SemSeri_DeveRetornar_ErrosCorrespondente()
    {
        // Arranjo
        Disciplina disciplina = new Disciplina("Matematica");

        Materia materia = new Materia("viru", 0, disciplina);
        // Ação
        List<string> erros = materia.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual("O campo \"Série\" deve ser preenchido.", erros.First());
    }

    [TestMethod]
    public void Validar_SemDiscplina_DeveRetornar_ErrosCorrespondente()
    {
        // Arranjo
        Disciplina disciplina = null;

        Materia materia = new Materia("vitu", 5, disciplina);
        // Ação
        List<string> erros = materia.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual("O campo \"Disciplina\" deve ser preenchido.", erros.First());
    }

    [TestMethod]
    public void Validar_DeveAtualizar_NomeSerieDisciplina()
    {
        // Arranjo
        Disciplina disciplina = new Disciplina("Matematica");
        Materia materia = new Materia("dados", 6, disciplina);

        Disciplina disciplinaAtualizada = new Disciplina("Historia");
        Materia materiaAtualizada = new Materia("mongois", 5, disciplinaAtualizada);
        // Ação
        materia.Atualizar(materiaAtualizada);

        // Asserção
        Assert.AreEqual("mongois", materia.Nome);
        Assert.AreEqual(5, materia.Serie);
        Assert.AreSame(disciplinaAtualizada, materia.Disciplina); // AreSame a mesma referencia do obj se disciplinaAtualizada esata na materia.Discplina
    }
}
