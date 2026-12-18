# BackendBar

---
## Comunicación entre componentes en Blazor
1. ¿Qué componente administra la variable energia? ¿Por qué el hijo no la modifica directamente?
   El componente padre administra y es porque el hijo no tiene acceso a esa variable
3. ¿Por qué en el padre se escribe AlJugar="RestarEnergia" y no AlJugar="RestarEnergia()"?
   Porque al usar los paréntesis se hace que se ejecute siempre
5. ¿Qué tipo de dato viaja del hijo al padre en este ejercicio? ¿Dónde se declara ese tipo?
   Viaja el int que corresponde a la energía. y se lo declara en el padre.
7. Si quisieras que el botón Jugar restara 2 de energía en lugar de 1, ¿qué cambiarías y en qué
archivo?
  En el componente hijo, al momento de escribir el método NotificarJuego, la línea quedaría así
     await AlJugar.InvokeAsync(1);
