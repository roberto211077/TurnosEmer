function inicializarFormularioTurnos(urlObtenerPaciente) {

	$("#PacienteId").change(async function () {
		const valorSeleccionado = $(this).val();

        document.getElementById("mensajeError").textContent = "";

		console.log(valorSeleccionado);

		const respuesta = await fetch(urlObtenerPaciente, {
			method: 'POST',
			body: valorSeleccionado,
			headers: {
				'Content-Type': 'application/json'
			}
		});

		const json = await respuesta.json();


		document.getElementById("IdPacienteNombre").textContent = json.nombre;
		document.getElementById("IdPacienteDni").textContent = `DNI: ${json.dni}`;

		console.log(json);
	})
}