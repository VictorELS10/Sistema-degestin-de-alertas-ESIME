function subirArchivo(input) {
    var archivo = input.files[0];
    if (!archivo) return;

    var formData = new FormData();
    formData.append("archivo", archivo);

    fetch('/Mantenedor/SubirImagen', {
        method: 'POST',
        body: formData
    })
        .then(response => response.text())
        .then(nombreArchivo => {
            // Copiar el nombre del archivo al input de texto
            document.getElementById('Evidencia').value = nombreArchivo;
        })
        .catch(err => console.error('Error al subir archivo:', err));
}
