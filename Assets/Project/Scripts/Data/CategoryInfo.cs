namespace MestreDoPC
{
    // Explicação de cada categoria. Usada na loja (níveis com ajuda) e no Manual de Peças.
    public static class CategoryInfo
    {
        // Introdução da primeira encomenda (GDD 4.1.2): uma página por peça, na ordem em que são montadas.
        public static Slide[] IntroSlides()
        {
            var order = new[]
            {
                ComponentCategory.Case, ComponentCategory.Motherboard, ComponentCategory.Cpu, ComponentCategory.Cooler,
                ComponentCategory.Ram, ComponentCategory.Storage, ComponentCategory.Gpu, ComponentCategory.Psu
            };
            var slides = new Slide[order.Length + 1];
            slides[0] = new Slide
            {
                title = "Antes da primeira encomenda",
                text = "Um computador é um conjunto de peças que precisam combinar entre si. Conheça cada uma delas e o que conferir na hora da compra.\n" +
                       "<color=#8FB8E8>Não precisa decorar: a loja repete essas dicas, e o Manual de Peças fica disponível durante a partida.</color>"
            };
            for (int i = 0; i < order.Length; i++)
                slides[i + 1] = new Slide
                {
                    title = CategoryLabels.Of(order[i]),
                    text = $"{Role(order[i])}\n<color=#8FB8E8>{Tip(order[i])}</color>",
                    image = PartModelLibrarySO.IconOf(order[i])
                };
            return slides;
        }

        // O que a peça faz.
        public static string Role(ComponentCategory c)
        {
            switch (c)
            {
                case ComponentCategory.Motherboard:
                    return "Liga todas as peças do computador e permite que elas se comuniquem. É nela que encaixam o processador, a memória e a placa de vídeo.";
                case ComponentCategory.Cpu:
                    return "O processador executa os programas e faz os cálculos do computador. Mais núcleos ajudam em edição, renderização e várias tarefas ao mesmo tempo.";
                case ComponentCategory.Ram:
                    return "Guarda por um momento os dados que os programas estão usando. Com pouca memória, o computador trava ao abrir muita coisa.";
                case ComponentCategory.Storage:
                    return "Guarda o sistema, os programas e os arquivos, mesmo com o PC desligado. SSDs são bem mais rápidos que HDs.";
                case ComponentCategory.Gpu:
                    return "Gera as imagens da tela. É essencial em jogos, edição de vídeo e 3D. Se o processador tiver vídeo integrado, ela é opcional.";
                case ComponentCategory.Psu:
                    return "Transforma a energia da tomada e alimenta todas as peças. Se for fraca demais, o PC não liga ou desliga sozinho.";
                case ComponentCategory.Cooler:
                    return "Retira o calor do processador. Sem ele, ou com um modelo fraco, o processador superaquece.";
                case ComponentCategory.Case:
                    return "A caixa que protege e organiza as peças. Nela são presos a placa-mãe, a fonte e os discos, e ela ajuda a circular o ar.";
                default:
                    return "";
            }
        }

        // O que olhar na hora de escolher.
        public static string Tip(ComponentCategory c)
        {
            switch (c)
            {
                case ComponentCategory.Motherboard: return "Confira: o soquete deve ser igual ao do processador, e o tipo de memória (DDR4 ou DDR5) igual ao dos módulos.";
                case ComponentCategory.Cpu:         return "Confira: o soquete deve ser igual ao da placa-mãe. Veja também se há vídeo integrado e se o cooler acompanha.";
                case ComponentCategory.Ram:         return "Confira: o tipo (DDR4 ou DDR5) deve ser o da placa-mãe. Use módulos iguais.";
                case ComponentCategory.Storage:     return "Confira: a capacidade pedida pelo cliente. O NVMe encaixa na placa-mãe; HD e SSD SATA vão na baia. Dá para usar um de cada, e as capacidades se somam.";
                case ComponentCategory.Gpu:         return "Confira: a memória de vídeo pedida pelo cliente e se a fonte aguenta o consumo.";
                case ComponentCategory.Psu:         return "Confira: some o consumo do processador e da placa de vídeo, mais 80 W do restante, e deixe 25% de folga.";
                case ComponentCategory.Cooler:      return "Confira: deve aceitar o soquete da placa-mãe e dissipar pelo menos o consumo (TDP) do processador. Se o seu processador veio com cooler, não precisa comprar outro.";
                case ComponentCategory.Case:        return "Confira: o formato da placa-mãe (ATX, MicroATX ou MiniITX) precisa caber no gabinete.";
                default:                            return "";
            }
        }
    }
}
