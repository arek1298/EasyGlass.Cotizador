using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace EasyGlass.Cotizador
{
    public partial class MainWindow : Window
    {
        private bool menuVisible = true;

        public MainWindow()
        {
            InitializeComponent();
            CargarVisor3D();
        }

        public class MaterialCalculado
        {
            public string? Concepto { get; set; }
            public double PrecioPieza { get; set; }
            public double PrecioMetro { get; set; }
            public double Factor { get; set; }
            public double Suma { get; set; }
            public double Total { get; set; }
        }

        private void BtnToggleSidebar_Click(object sender, RoutedEventArgs e)
        {
            if (menuVisible)
            {
                colSidebar.Width = new GridLength(0);
                Sidebar.Visibility = Visibility.Collapsed;
                menuVisible = false;
            }
            else
            {
                Sidebar.Visibility = Visibility.Visible;
                colSidebar.Width = new GridLength(240);
                menuVisible = true;
            }
        }

        private void BtnCalcular_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtAncho.Text, out double ancho) ||
                !double.TryParse(txtAlto.Text, out double alto))
            {
                MessageBox.Show("Ingresa medidas válidas.");
                return;
            }

            double anchoM = ancho / 1000;
            double altoM = alto / 1000;

            List<MaterialCalculado> materiales = new();

            materiales.Add(new MaterialCalculado { Concepto = "HORIZONTALES" });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "14286 RIEL PARA VENTANA 2\"",
                PrecioPieza = 504,
                PrecioMetro = 82.62,
                Factor = Math.Round(anchoM * 2, 2),
                Suma = Math.Round((anchoM * 2) * 82.62, 2),
                Total = Math.Round((anchoM * 2) * 82.62, 2)
            });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "11837 ZOCLO DE 2\"",
                PrecioPieza = 264,
                PrecioMetro = 43.28,
                Factor = Math.Round(anchoM * 2, 2),
                Suma = Math.Round((anchoM * 2) * 43.28, 2),
                Total = Math.Round((anchoM * 2) * 43.28, 2)
            });

            materiales.Add(new MaterialCalculado { Concepto = "VERTICALES" });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "67518 JAMBA 2\"",
                PrecioPieza = 685,
                PrecioMetro = 112.30,
                Factor = Math.Round(altoM * 2, 2),
                Suma = Math.Round((altoM * 2) * 112.30, 2),
                Total = Math.Round((altoM * 2) * 112.30, 2)
            });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "39954 TRASLAPE VENTANA",
                PrecioPieza = 613,
                PrecioMetro = 100.49,
                Factor = Math.Round(altoM * 2, 2),
                Suma = Math.Round((altoM * 2) * 100.49, 2),
                Total = Math.Round((altoM * 2) * 100.49, 2)
            });

            materiales.Add(new MaterialCalculado { Concepto = "FIJOS" });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "BROCHE EMBUTIDO NEGRO",
                PrecioPieza = 38,
                Factor = 1,
                Suma = 38,
                Total = 38
            });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "CARRETILLAS PARA VENTANA DE 2\"",
                PrecioPieza = 20,
                Factor = 2,
                Suma = 40,
                Total = 40
            });

            materiales.Add(new MaterialCalculado { Concepto = "OTROS M2" });

            materiales.Add(new MaterialCalculado
            {
                Concepto = "TELA MOSQUITERA",
                PrecioMetro = 180,
                Factor = Math.Round(anchoM * altoM, 2),
                Suma = Math.Round((anchoM * altoM) * 180, 2),
                Total = Math.Round((anchoM * altoM) * 180, 2)
            });
            dgMateriales.ItemsSource = materiales;

            double totalMateriales = materiales.Sum(x => x.Total);
            double manoObra = 850;
            double otros = 120;
            double subtotal = totalMateriales + manoObra + otros;
            double descuento = subtotal * 0.05;
            double iva = (subtotal - descuento) * 0.16;
            double total = subtotal - descuento + iva;

            lblMateriales.Text = totalMateriales.ToString("C2");
            lblManoObra.Text = manoObra.ToString("C2");
            lblOtros.Text = otros.ToString("C2");
            lblSubtotal.Text = subtotal.ToString("C2");
            lblDescuento.Text = "-" + descuento.ToString("C2");
            lblIVA.Text = iva.ToString("C2");
            lblTotal.Text = total.ToString("C2") + " MXN";

            lblAnchoVista.Text = ancho.ToString("0");
            lblAltoVista.Text = alto.ToString("0");

            int divisiones = 3;

            if (cmbDivisiones.SelectedItem is System.Windows.Controls.ComboBoxItem itemDiv)
            {
                int.TryParse(itemDiv.Content.ToString(), out divisiones);
            }

            string colorHex = "#111827";

            if (cmbColor.SelectedItem is System.Windows.Controls.ComboBoxItem itemColor)
            {
                string color = itemColor.Content.ToString() ?? "";

                if (color.Contains("Negro"))
                    colorHex = "#111827";
                else if (color.Contains("Blanco"))
                    colorHex = "#FFFFFF";
                else if (color.Contains("Natural"))
                    colorHex = "#9CA3AF";
            }

            Actualizar3D(ancho, alto, divisiones, colorHex);
        }

        private async void Actualizar3D(double ancho, double alto, int divisiones, string colorHex)
        {
            string script = $@"
        if (window.actualizarVentana) {{
            window.actualizarVentana({ancho.ToString(System.Globalization.CultureInfo.InvariantCulture)},
                                     {alto.ToString(System.Globalization.CultureInfo.InvariantCulture)},
                                     {divisiones},
                                     '{colorHex}');
        }}
    ";

            await web3D.CoreWebView2.ExecuteScriptAsync(script);
        }
        private async void CargarVisor3D()

        {
           
            await web3D.EnsureCoreWebView2Async();

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string threePath = System.IO.Path.Combine(basePath, "Assets", "3d", "three.min.js");
            string threeUrl = new Uri(threePath).AbsoluteUri;


            string html = @"
        < !DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<style>
    body { margin:0; overflow:hidden; background:#e5e7eb; }
    canvas { display:block; }
</style>
</head>
<body>
<script src='https://unpkg.com/three@0.160.0/build/three.min.js'></script>
<script>
    const scene = new THREE.Scene();
    scene.background = new THREE.Color(0xe5e7eb);

    const camera = new THREE.PerspectiveCamera(45, window.innerWidth/window.innerHeight, 0.1, 1000);
    camera.position.set(0, 0.3, 6);

    const renderer = new THREE.WebGLRenderer({ antialias:true });
    renderer.setSize(window.innerWidth, window.innerHeight);
    document.body.appendChild(renderer.domElement);

    scene.add(new THREE.AmbientLight(0xffffff, 0.7));

    const light = new THREE.DirectionalLight(0xffffff, 1);
    light.position.set(5,5,5);
    scene.add(light);

    let grupoVentana = new THREE.Group();
    scene.add(grupoVentana);

    let aluminio;
    const vidrio = new THREE.MeshStandardMaterial({
        color: 0x93c5fd,
        transparent:true,
        opacity:0.35
    });

    function limpiarVentana(){
        while(grupoVentana.children.length > 0){
            grupoVentana.remove(grupoVentana.children[0]);
        }
    }

    function box(x,y,z,w,h,d,mat){
        const geo = new THREE.BoxGeometry(w,h,d);
        const mesh = new THREE.Mesh(geo, mat);
        mesh.position.set(x,y,z);
        grupoVentana.add(mesh);
        return mesh;
    }

    window.actualizarVentana = function(anchoMm, altoMm, divisiones, colorHex){
        limpiarVentana();

        aluminio = new THREE.MeshStandardMaterial({
            color: new THREE.Color(colorHex),
            metalness: 0.4,
            roughness: 0.25
        });

        let ancho = anchoMm / 450;
        let alto = altoMm / 450;

        if(ancho < 2.5) ancho = 2.5;
        if(ancho > 5.5) ancho = 5.5;

        if(alto < 1.8) alto = 1.8;
        if(alto > 3.5) alto = 3.5;

        const grosor = 0.15;
        const profundidad = 0.18;

        // Marco exterior
        box(0, alto/2, 0, ancho, grosor, profundidad, aluminio);
        box(0,-alto/2, 0, ancho, grosor, profundidad, aluminio);
        box(-ancho/2,0, 0, grosor, alto, profundidad, aluminio);
        box( ancho/2,0, 0, grosor, alto, profundidad, aluminio);

        // Divisiones internas
        const anchoSeccion = ancho / divisiones;

        for(let i = 1; i < divisiones; i++){
            const x = -ancho/2 + (anchoSeccion * i);
            box(x, 0, 0, 0.12, alto, profundidad, aluminio);
        }

        // Vidrios por sección
        for(let i = 0; i < divisiones; i++){
            const x = -ancho/2 + (anchoSeccion * i) + (anchoSeccion/2);
            box(x, 0, -0.03, anchoSeccion - 0.25, alto - 0.35, 0.04, vidrio);
        }
    }

    window.actualizarVentana(1800, 1200, 3, '#111827');

    function animate(){
        requestAnimationFrame(animate);
        grupoVentana.rotation.y += 0.004;
        renderer.render(scene,camera);
    }

    animate();

    window.addEventListener('resize', ()=>{
        camera.aspect = window.innerWidth/window.innerHeight;
        camera.updateProjectionMatrix();
        renderer.setSize(window.innerWidth, window.innerHeight);
    });
</script>
</body>
</html>";

            web3D.NavigateToString(html);
        }
    }
}
