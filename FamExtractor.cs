public static void ExtractFamily(UIDocument uiDoc)
		{	
			Document doc = uiDoc.Document;
			// 1. Buscar la familia en el documento actual por su nombre
				Reference referencia = uiDoc.Selection.PickObject(ObjectType.Element, "Selecciona un elemento para extraer su familia");
        
		        if (referencia == null) return;
		
		        // 2. Obtener el elemento a partir de la referencia
		        Element elemento = doc.GetElement(referencia);
		
		        // 3. Obtener la Familia a través del FamilyInstance y su FamilySymbol
		        FamilyInstance instancia = elemento as FamilyInstance;
		        if (instancia == null)
		        {
		            TaskDialog.Show("Error", "El elemento seleccionado no es una instancia de familia cargable.");
		            return;
		        }
		
		        FamilySymbol simbolo = instancia.Symbol;
		        Family family = simbolo.Family;
				
				if (family == null)
				{
				    TaskDialog.Show("Error", "No se encontró la familia en el documento.");
				    return;
				}
				
				// 2. Comprobar si la familia se puede editar (las familias del sistema como muros no se pueden extraer)
				if (!family.IsEditable)
				{
				    TaskDialog.Show("Error", "Esta familia no es editable (puede ser una familia de sistema).");
				    return;
				}
				
				// 3. Abrir la familia en segundo plano
				Document docFamily = doc.EditFamily(family);
				
				if (docFamily != null)
				{
					string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
				    // 4. Configurar la ruta completa para guardar el archivo .rfa
				    string savePath = Path.Combine(desktop, family.Name + ".rfa");
				
				    SaveAsOptions options = new SaveAsOptions { OverwriteExistingFile = true };
				    
				    // 5. Guardar la familia y cerrar el documento en segundo plano
				    docFamily.SaveAs(savePath, options);
				    docFamily.Close(false);
				
				    TaskDialog.Show("Éxito", "Familia " + family.Name + "extraída correctamente en: " + savePath);
				}
	
		}
