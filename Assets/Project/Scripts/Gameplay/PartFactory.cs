using UnityEngine;

namespace MestreDoPC
{
    public static class PartFactory
    {
        private const float MinColliderWidth = 0.09f;   // peças finas (RAM) continuam fáceis de clicar

        // Peça pronta para a bancada: raiz (posição e lógica) > Body (animações) > modelo com collider.
        public static PartView Create(ComponentDataSO data, Vector3 position, Quaternion rotation)
        {
            var root = new GameObject(data.DisplayName);
            var body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);

            var shape = PartModelLibrarySO.ShapeOf(data);
            var visual = CreateVisual(shape, data.prefab);
            visual.transform.SetParent(body, false);

            // O gabinete tem dois visuais: fechado na bandeja, aberto na bancada.
            GameObject open = null;
            if (shape == PartShape.CaseClosed)
            {
                open = CreateVisual(PartShape.CaseOpen);
                open.transform.SetParent(body, false);
                open.SetActive(false);
            }

            TintAccents(root, BrandColor(data.brand));
            if (data.prefab == null && data is CpuDataSO cpu && cpu.hasIntegratedGraphics) AddIntegratedGraphicsBadge(body);

            root.transform.SetPositionAndRotation(position, rotation);
            var view = root.AddComponent<PartView>();
            view.Init(data, position, rotation, body, visual, open);
            return view;
        }

        // Modelo do Manual: o mesmo visual da bancada, sem a lógica da peça. Sem peça, mostra o padrão da categoria.
        public static GameObject CreatePreview(ComponentCategory category, ComponentDataSO data)
        {
            if (data == null) return CreateVisual(PartModelLibrarySO.ShapeOf(category));
            var visual = CreateVisual(PartModelLibrarySO.ShapeOf(data), data.prefab);
            TintAccents(visual, BrandColor(data.brand));
            return visual;
        }

        // Visual de um formato, com a base apoiada e o tamanho ajustado à bancada (usado pelas peças E pelos hologramas).
        // Sem modelo na biblioteca, vira um bloco colorido.
        public static GameObject CreateVisual(PartShape shape, GameObject modelOverride = null)
        {
            var holder = new GameObject(shape.ToString());
            Vector3 size = SizeOf(shape);
            float rest = RestHeight(shape);

            var model = modelOverride != null ? modelOverride : PartModelLibrarySO.ModelOf(shape);
            GameObject go;
            if (model != null)
            {
                go = Object.Instantiate(model, holder.transform);
                go.name = "Model";
                go.transform.localPosition = Vector3.zero;

                // Os modelos provisórios já estão no tamanho certo; os outros são ajustados por largura e profundidade.
                Bounds b = BoundsOf(go);
                float fit = Mathf.Min(size.x / Mathf.Max(0.0001f, b.size.x), size.z / Mathf.Max(0.0001f, b.size.z));
                if (Mathf.Abs(fit - 1f) > 0.12f) go.transform.localScale *= fit;
                b = BoundsOf(go);
                go.transform.localPosition += new Vector3(-b.center.x, -rest - b.min.y, -b.center.z);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.SetParent(holder.transform, false);
                go.transform.localScale = size;
                go.transform.localPosition = new Vector3(0f, size.y * 0.5f - rest, 0f);
                go.GetComponent<Renderer>().material.color = ColorOf(CategoryOf(shape));
            }

            foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            AddCollider(holder, shape, rest);
            return holder;
        }

        private static void AddCollider(GameObject holder, PartShape shape, float rest)
        {
            Bounds b = BoundsOf(holder);
            // Placa-mãe e gabinete aberto têm outras peças em cima: só a base deles recebe o clique.
            float height = shape == PartShape.Motherboard ? 0.05f : shape == PartShape.CaseOpen ? 0.02f : b.size.y;

            var box = holder.AddComponent<BoxCollider>();
            box.size = new Vector3(Mathf.Max(MinColliderWidth, b.size.x), height, Mathf.Max(MinColliderWidth, b.size.z));
            box.center = new Vector3(b.center.x, -rest + height * 0.5f, b.center.z);
        }

        public static Bounds BoundsOf(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one * 0.2f);
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        private static void AddIntegratedGraphicsBadge(Transform body)
        {
            var badge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            badge.name = "iGPU Badge";
            Object.Destroy(badge.GetComponent<Collider>());   // não atrapalha o clique na CPU
            badge.transform.SetParent(body, false);
            badge.transform.localPosition = new Vector3(0.05f, 0.018f, 0.05f);
            badge.transform.localScale = new Vector3(0.045f, 0.012f, 0.045f);
            badge.GetComponent<Renderer>().material.color = new Color(0.25f, 0.9f, 1f);
        }

        // ---------------------------------------------------------------- cores

        // Os materiais com nome "PM_Accent" recebem a cor da marca, para diferenciar modelos da mesma categoria.
        private static void TintAccents(GameObject root, Color color)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                bool any = false;
                foreach (var m in r.sharedMaterials) any |= m != null && m.name.StartsWith("PM_Accent");
                if (!any) continue;
                foreach (var m in r.materials) if (m.name.StartsWith("PM_Accent")) m.color = color;
            }
        }

        private static Color BrandColor(string brand) => brand switch
        {
            "AMD"           => new Color(0.92f, 0.36f, 0.16f),
            "ASRock"        => new Color(0.45f, 0.80f, 0.88f),
            "ASUS"          => new Color(0.30f, 0.48f, 0.92f),
            "Cooler Master" => new Color(0.58f, 0.34f, 0.84f),
            "Corsair"       => new Color(0.95f, 0.80f, 0.18f),
            "DeepCool"      => new Color(0.12f, 0.74f, 0.64f),
            "Gigabyte"      => new Color(0.96f, 0.52f, 0.12f),
            "Intel"         => new Color(0.12f, 0.55f, 0.95f),
            "Kingston"      => new Color(0.86f, 0.18f, 0.24f),
            "MSI"           => new Color(0.82f, 0.12f, 0.20f),
            "NVIDIA"        => new Color(0.48f, 0.76f, 0.12f),
            "Seagate"       => new Color(0.42f, 0.76f, 0.34f),
            "WD"            => new Color(0.18f, 0.42f, 0.88f),
            _               => new Color(0.18f, 0.62f, 0.95f)
        };

        public static Color ColorOf(ComponentCategory c) => c switch
        {
            ComponentCategory.Motherboard => new Color(0.10f, 0.50f, 0.20f),
            ComponentCategory.Cpu         => new Color(0.60f, 0.60f, 0.65f),
            ComponentCategory.Ram         => new Color(0.20f, 0.40f, 0.90f),
            ComponentCategory.Storage     => new Color(0.95f, 0.60f, 0.15f),
            ComponentCategory.Gpu         => new Color(0.75f, 0.15f, 0.55f),
            ComponentCategory.Psu         => new Color(0.15f, 0.15f, 0.15f),
            ComponentCategory.Cooler      => new Color(0.20f, 0.80f, 0.85f),
            ComponentCategory.Case        => new Color(0.32f, 0.35f, 0.42f),
            _                             => Color.white
        };

        // ---------------------------------------------------------------- medidas

        // Largura, altura e profundidade reservadas na bancada (a altura só vale para o bloco de reserva).
        private static Vector3 SizeOf(PartShape s) => s switch
        {
            PartShape.Motherboard => new Vector3(1.00f, 0.05f, 0.80f),
            PartShape.Cpu         => new Vector3(0.20f, 0.04f, 0.20f),
            PartShape.Ram         => new Vector3(0.08f, 0.12f, 0.35f),
            PartShape.SsdSata     => new Vector3(0.30f, 0.05f, 0.20f),
            PartShape.Hdd         => new Vector3(0.30f, 0.06f, 0.21f),
            PartShape.SsdNvme     => new Vector3(0.24f, 0.03f, 0.08f),
            PartShape.Gpu         => new Vector3(0.81f, 0.12f, 0.26f),
            PartShape.Psu         => new Vector3(0.51f, 0.30f, 0.40f),
            PartShape.Cooler      => new Vector3(0.28f, 0.17f, 0.28f),
            PartShape.CaseClosed  => new Vector3(0.44f, 0.40f, 0.22f),
            PartShape.CaseOpen    => new Vector3(3.10f, 0.03f, 1.10f),
            _                     => Vector3.one * 0.2f
        };

        // Distância do ponto de encaixe até a base da peça.
        private static float RestHeight(PartShape s) => s switch
        {
            PartShape.Cpu or PartShape.Ram or PartShape.Gpu => 0.02f,
            PartShape.SsdNvme or PartShape.CaseOpen         => 0.015f,
            PartShape.Psu                                   => 0.15f,
            PartShape.Cooler                                => 0.05f,
            PartShape.CaseClosed                            => 0.2f,
            _                                               => 0.025f
        };

        // Altura em que a peça fica apoiada na bandeja.
        public static float TrayHeight(ComponentDataSO data) => RestHeight(PartModelLibrarySO.ShapeOf(data)) + 0.01f;

        private static ComponentCategory CategoryOf(PartShape s) => s switch
        {
            PartShape.Motherboard => ComponentCategory.Motherboard,
            PartShape.Cpu         => ComponentCategory.Cpu,
            PartShape.Ram         => ComponentCategory.Ram,
            PartShape.Gpu         => ComponentCategory.Gpu,
            PartShape.Psu         => ComponentCategory.Psu,
            PartShape.Cooler      => ComponentCategory.Cooler,
            PartShape.CaseClosed or PartShape.CaseOpen => ComponentCategory.Case,
            _                     => ComponentCategory.Storage
        };
    }
}
