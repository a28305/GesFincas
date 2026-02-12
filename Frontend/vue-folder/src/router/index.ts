import { createRouter, createWebHistory } from 'vue-router'
import Home from '@/views/Home.vue'
import Movie from '@/views/Movie.vue'
import Createmovie from '@/views/Createmovie.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'home',
      component: Home,
    },
    {
       path: '/movies',
      name: 'movies',
      component: Movie,
    },
      {
       path: '/create',
      name: 'create',
      component: Createmovie,
    }
  ],
})

export default router
