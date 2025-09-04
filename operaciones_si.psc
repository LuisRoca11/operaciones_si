Algoritmo operaciones_si
	//Realizar un programa que lea por teclado dos números, si el primero es mayor al segundo informar su suma y diferencia, en caso contrario informar el producto y la división del primero respecto al segundo.
	Definir num1, num2, suma, resta, producto Como Entero;
	Definir division Como Real;
	
	Escribir "Ingrese el numero 1: ";
	Leer num1;
	
	Escribir "Ingrese el numero 2: ";
	Leer num2;
	
	Si num1>=num2 Entonces
		suma<-num1+num2;
		resta<-num1-num2;
		Escribir "El resultado de la suma es: " suma;
		Escribir "El resultado de la resta es: " resta;
	SiNo
		producto<-num1*num2;
		division<-num1/num2;
		Escribir "El producto de los numeros es: " producto;
		Escribir "La division de los numeros es: " division;
	Fin Si
	
FinAlgoritmo
