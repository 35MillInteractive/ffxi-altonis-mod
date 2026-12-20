'use strict'
const byId = id => document.getElementById(id)
const eras = {
  3: { name: 'Adoulin Opening', first: 1, last: 10, previous: 0, giftCap: 550 },
  4: { name: 'Adoulin Finale', first: 11, last: 15, previous: 550, giftCap: 1200 },
  5: { name: 'Reisenjima', first: 16, last: 20, previous: 1200, giftCap: 2100 }
}
const catalog = window.altonisCapacity
const jp = value => value.toLocaleString('en-US') + ' JP'
const total = rank => rank * (rank + 1) / 2

function tierDetails(job, categoryId, eraNumber) {
  const era = eras[eraNumber]
  const category = catalog[job].categories[categoryId - 1]
  return {
    era, category,
    ranks: Array.from({length: era.last - era.first + 1}, (_, index) => {
      const rank = era.first + index
      return [rank, jp(rank), jp(total(rank)), effectAt(category, rank)]
    }),
    gifts: catalog[job].gifts.filter(([threshold]) => threshold > era.previous && threshold <= era.giftCap)
  }
}

function effectAt(category, rank) {
  if (category.scale) return category.effect + ' +' + (category.scale * rank) + category.unit
  if (!category.description) return 'Runtime benefit unverified.'
  const estimate = category.description.replace(/([+-])(\d+)(?!\d)/g, (_, sign, amount) => sign + (Number(amount) * rank))
  return (category.referenced ? 'Listed at this rank · ' : 'Definition only · ') + estimate
}

function appendRows(target, rows) {
  target.replaceChildren()
  for (const values of rows) {
    const row = target.insertRow()
    for (const value of values) row.insertCell().textContent = value
  }
}

function start() {
  const job = byId('job')
  const category = byId('category')
  const buttons = [...document.querySelectorAll('[data-tier]')]
  const query = new URLSearchParams(location.search)
  let pack = Number(query.get('pack'))
  if (!eras[pack]) pack = 3

  for (const key of Object.keys(catalog)) job.add(new Option(key, key))
  if (Object.hasOwn(catalog, query.get('job'))) job.value = query.get('job')

  function draw() {
    const {era, ranks, gifts} = tierDetails(job.value, Number(category.value), pack)
    for (const button of buttons) button.setAttribute('aria-pressed', String(Number(button.dataset.tier) === pack))
    byId('rank-heading').textContent = era.name + ' · ' + job.value + ' ranks ' + era.first + '–' + era.last
    byId('tier-summary').textContent = jp(total(era.last) - total(era.first - 1)) +
      ' to finish these ranks in one category. ' + jp(era.giftCap) + ' total across all categories in this era.'
    byId('command').textContent = 'Mog House command · !capacity spend ' + category.value
    appendRows(byId('rank-rows'), ranks)
    appendRows(byId('gift-rows'), gifts.map(([threshold, gift]) => [jp(threshold), gift]))
  }

  function changeJob() {
    category.replaceChildren()
    const list = byId('category-rows')
    list.replaceChildren()
    for (const item of catalog[job.value].categories) {
      category.add(new Option(item.id + ' · ' + item.label, item.id))
      const entry = document.createElement('li')
      const button = document.createElement('button')
      button.type = 'button'
      button.textContent = item.label
      button.onclick = () => { category.value = item.id; draw() }
      entry.append(button)
      list.append(entry)
    }
    draw()
  }

  job.onchange = changeJob
  category.onchange = draw
  for (const button of buttons) button.onclick = () => { pack = Number(button.dataset.tier); draw() }
  changeJob()
}

if (typeof document !== 'undefined') start()
if (typeof module !== 'undefined') module.exports = {tierDetails}
