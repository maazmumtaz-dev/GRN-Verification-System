import Vue from 'https://cdn.jsdelivr.net/npm/vue@2/dist/vue.esm.browser.js'
import App from './App.vue'

// 📌 Vue-notus ke saare components import karein
import Navbar from './components/Navbars/AdminNavbar.vue'
import Sidebar from './components/Sidebar/Sidebar.vue'
import CardStats from './components/Cards/CardStats.vue'
import CardTable from './components/Cards/CardTable.vue'

// 📌 Components register karein
Vue.component('navbar-component', Navbar)
Vue.component('sidebar-component', Sidebar)
Vue.component('card-stats', CardStats)
Vue.component('card-table', CardTable)

new Vue({
    el: '#app',
    render: h => h(App)
})