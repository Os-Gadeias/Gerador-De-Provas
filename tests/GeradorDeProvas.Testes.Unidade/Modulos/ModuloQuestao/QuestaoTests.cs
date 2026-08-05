using GeradorDeProvas.Dominio.Modulos.ModuloDisciplina;
using GeradorDeProvas.Dominio.Modulos.ModuloMateria;
using GeradorDeProvas.Dominio.Modulos.ModuloQuestao;

namespace GeradorDeProvas.Testes.Unidade.Modulos.ModuloQuestao;

[TestClass]
public sealed class QuestaoTests
{
    [TestMethod]
    public void Construtor_DeveVincular_CadaAlternatica_AQuestao()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [new Alternativa("3", false), new Alternativa("4", true)];

        // Ação
        Questao questao = new Questao("Quanto e 2 + 2", materia, alternativas);

        bool alternativasVinculadas = questao.Alternativas
            .All(a => ReferenceEquals(questao, a.Questao));
        // Asserção
        Assert.IsTrue(alternativasVinculadas);
    }

    [TestMethod]
    public void Validar_SemEnunciado_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [new Alternativa("3", false), new Alternativa("4", true)];

        Questao questao = new Questao("", materia, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "O campo \"Enunciado\" deve ser preenchido e conter no máximo 2000 caracteres.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_SemMateria_DeveRetotnar_ErroCorrespondente()
    {
        // Arranjo
        List<Alternativa> alternativas = [new Alternativa("3", false), new Alternativa("4", true)];

        Questao questao = new Questao("quanto e 2+2", null, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "O campo \"Matéria\" deve ser preenchido.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_SemAlternativas_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));

        Questao questao = new Questao("quanto e 2+2", materia, null);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "A questão deve possuir no mínimo duas alternativas.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_ComPoucasAlternativas_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [new Alternativa("4", true)];

        Questao questao = new Questao("quanto e 2+2", materia, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "A questão deve possuir no mínimo duas alternativas.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_ComMuitasAlternativas_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [new Alternativa("4", true),
                                             new Alternativa("1", false),
                                             new Alternativa("2", false),
                                             new Alternativa("3", false),
                                             new Alternativa("5", false)];

        Questao questao = new Questao("quanto e 2+2", materia, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "A questão deve possuir no máximo quatro alternativas.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_SemAlternativaCorreta_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [ new Alternativa("1", false),
                                             new Alternativa("2", false),
                                             new Alternativa("3", false),
                                             new Alternativa("5", false)];

        Questao questao = new Questao("quanto e 2+2", materia, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "A questão deve possuir uma alternativa correta.",
            erros.First()
        );
    }

    [TestMethod]
    public void Validar_ComMuitasAlternativasCorretar_DeveRetornar_ErroCorrespondente()
    {
        // Arranjo
        Materia materia = new Materia("calculo", 7, new Disciplina("Matematica"));
        List<Alternativa> alternativas = [ new Alternativa("1", true),
                                             new Alternativa("2", true),
                                             new Alternativa("3", false),
                                             new Alternativa("5", false)];

        Questao questao = new Questao("Quanto e 2+2", materia, alternativas);
        // Ação
        List<string> erros = questao.Validar();

        // Asserção
        Assert.HasCount(1, erros);
        Assert.AreEqual(
            "A questão deve possuir apenas uma alternativa correta.",
            erros.First()
        );
    }
}
