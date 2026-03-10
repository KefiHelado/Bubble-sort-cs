public void Burbuja(int[] v) {          
    int aux;
    for (int i = 0; i < v.Length - 1; i++) {
        for (int j = 0; j < v.Length – 1 - i; j++) {
            if (v[j] > v[j+1]) {
                aux = v[j];
                v[j] = v[j + 1];
                v[j + 1] = aux;
            }        
        }               
    }
}
 