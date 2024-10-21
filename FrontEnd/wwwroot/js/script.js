// Carrusel 1
const fila1 = document.querySelector('.carousel1');
const peliculas1 = document.querySelectorAll('.carousel1 .pelicula');
const flechaIzquierda1 = document.getElementById('flecha-izquierda-1');
const flechaDerecha1 = document.getElementById('flecha-derecha-1');

// Event Listener para la flecha derecha del Carrusel 1
flechaDerecha1.addEventListener('click', () => {
	fila1.scrollLeft += fila1.offsetWidth;

	const indicadorActivo1 = document.querySelector('.indicadores1 .activo');
	if (indicadorActivo1 && indicadorActivo1.nextSibling) {
		indicadorActivo1.nextSibling.classList.add('activo');
		indicadorActivo1.classList.remove('activo');
	}
});

// Event Listener para la flecha izquierda del Carrusel 1
flechaIzquierda1.addEventListener('click', () => {
	fila1.scrollLeft -= fila1.offsetWidth;

	const indicadorActivo1 = document.querySelector('.indicadores1 .activo');
	if (indicadorActivo1 && indicadorActivo1.previousSibling) {
		indicadorActivo1.previousSibling.classList.add('activo');
		indicadorActivo1.classList.remove('activo');
	}
});

// Paginación del Carrusel 1
const numeroPaginas1 = Math.ceil(peliculas1.length / 5);
for (let i = 0; i < numeroPaginas1; i++) {
	const indicador1 = document.createElement('button');
	if (i === 0) indicador1.classList.add('activo');
	document.querySelector('.indicadores1').appendChild(indicador1);

	indicador1.addEventListener('click', (e) => {
		fila1.scrollLeft = i * fila1.offsetWidth;
		document.querySelector('.indicadores1 .activo').classList.remove('activo');
		e.target.classList.add('activo');
	});
}

peliculas1.forEach((pelicula) => {
	pelicula.addEventListener('mouseenter', (e) => {
		const elemento = e.currentTarget;
		setTimeout(() => {
			peliculas1.forEach(pelicula => pelicula.classList.remove('hover'));
			elemento.classList.add('hover');
		}, 10);
	});
});

fila1.addEventListener('mouseleave', () => {
	peliculas1.forEach(pelicula => pelicula.classList.remove('hover'));
});






// Carrusel 2
const fila2 = document.querySelector('.carousel2');
const peliculas2 = document.querySelectorAll('.carousel2 .pelicula');
const flechaIzquierda2 = document.getElementById('flecha-izquierda-2');
const flechaDerecha2 = document.getElementById('flecha-derecha-2');

// Event Listener para la flecha derecha del Carrusel 2
flechaDerecha2.addEventListener('click', () => {
	fila2.scrollLeft += fila2.offsetWidth;

	const indicadorActivo2 = document.querySelector('.indicadores2 .activo');
	if (indicadorActivo2 && indicadorActivo2.nextSibling) {
		indicadorActivo2.nextSibling.classList.add('activo');
		indicadorActivo2.classList.remove('activo');
	}
});

// Event Listener para la flecha izquierda del Carrusel 2
flechaIzquierda2.addEventListener('click', () => {
	fila2.scrollLeft -= fila2.offsetWidth;

	const indicadorActivo2 = document.querySelector('.indicadores2 .activo');
	if (indicadorActivo2 && indicadorActivo2.previousSibling) {
		indicadorActivo2.previousSibling.classList.add('activo');
		indicadorActivo2.classList.remove('activo');
	}
});

// Paginación del Carrusel 2
const numeroPaginas2 = Math.ceil(peliculas2.length / 5);
for (let i = 0; i < numeroPaginas2; i++) {
	const indicador2 = document.createElement('button');
	if (i === 0) indicador2.classList.add('activo');
	document.querySelector('.indicadores2').appendChild(indicador2);

	indicador2.addEventListener('click', (e) => {
		fila2.scrollLeft = i * fila2.offsetWidth;
		document.querySelector('.indicadores2 .activo').classList.remove('activo');
		e.target.classList.add('activo');
	});
}


peliculas2.forEach((pelicula) => {
	pelicula.addEventListener('mouseenter', (e) => {
		const elemento = e.currentTarget;
		setTimeout(() => {
			peliculas2.forEach(pelicula => pelicula.classList.remove('hover'));
			elemento.classList.add('hover');
		}, 10);
	});
});

fila2.addEventListener('mouseleave', () => {
	peliculas2.forEach(pelicula => pelicula.classList.remove('hover'));
});





