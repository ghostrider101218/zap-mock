import { Routes } from '@angular/router';
import { adminGuard, authGuard } from './core/auth.guard';
import { AdminForm } from './pages/admin/admin-form';
import { AdminLista } from './pages/admin/admin-lista';
import { AdminMensajes } from './pages/admin/admin-mensajes';
import { Comunicados } from './pages/comunicados/comunicados';
import { Contacto } from './pages/contacto/contacto';
import { Detalle } from './pages/detalle/detalle';
import { Home } from './pages/home/home';
import { Login } from './pages/login/login';
import { Perfil } from './pages/perfil/perfil';
import { Registro } from './pages/registro/registro';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'comunicados', component: Comunicados },
  { path: 'comunicados/:id', component: Detalle },
  { path: 'login', component: Login },
  { path: 'registro', component: Registro },
  { path: 'contacto', component: Contacto },
  { path: 'perfil', component: Perfil, canActivate: [authGuard] },
  { path: 'admin', component: AdminLista, canActivate: [adminGuard] },
  { path: 'admin/nuevo', component: AdminForm, canActivate: [adminGuard] },
  { path: 'admin/mensajes', component: AdminMensajes, canActivate: [adminGuard] },
  { path: 'admin/:id/editar', component: AdminForm, canActivate: [adminGuard] },
  { path: '**', redirectTo: '' }
];
