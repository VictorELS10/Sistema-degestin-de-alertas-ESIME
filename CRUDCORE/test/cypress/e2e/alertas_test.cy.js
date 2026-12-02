// 🔹 IMPORTS al inicio
import { faker } from '@faker-js/faker';

describe('Registro simple de usuario', () => {
  it('Llena el formulario de registro', () => {
    cy.visit('http://localhost:5062/'); // tu página principal
    cy.contains('Registrarse').click(); // si tu página inicial ya tiene botón, si no, ir directo al URL de registro
    cy.get('input[placeholder="Nombre Completo"]').type('Juan Pérez'); // nombre
    cy.get('input[placeholder="Correo"]').type('juan@example.com'); // correo
    cy.get('input[placeholder="Contraseña"]').type('123456'); // contraseña
    cy.get('form').submit(); // envía el formulario
    cy.contains('Usuario registrado con éxito').should('exist'); // verifica mensaje
  });
});

