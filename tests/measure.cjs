const fs = require('node:fs')
const path = require('node:path')
const assert = require('node:assert/strict')
const [port, root, state, family] = process.argv.slice(2)
const pause = ms=>new Promise(r=>setTimeout(r,ms))
const address = 'http://127.0.0.1:'+port
async function work(){
  let target
  for(let n=0;n<90 && !target;n++){
    await pause(400)
    const pages = await fetch(address+'/json/list').then(r=>r.json()).catch(()=>[])
    target=pages.find(p=>p.url.includes('/workbench.html') && decodeURI(p.url).toLowerCase().includes(root.replaceAll('\\','/').toLowerCase()))
    if (n===30) console.log(pages.map(p=>p.url))
  }
  assert.ok(target,'No matching private workbench')
  const ws=new WebSocket(target.webSocketDebuggerUrl)
  await new Promise(r=>ws.onopen=r)
  let id=0
  const pending=new Map()
  ws.onmessage=({data})=>{
    const msg=JSON.parse(data)
    const done=pending.get(msg.id)
    if(done) done(msg.result)
  }
  function call(method,params={}){
    return new Promise(resolve=>{
      pending.set(++id,resolve)
      ws.send(JSON.stringify({id,method,params}))
    })
  }
  const read=async expression=>(await call('Runtime.evaluate',{expression,returnByValue:true})).result.value
  try{
    const selectors={
      menu:'.menubar-menu-title',side:'.explorer-item .label-name',
      tab:'.tabs-container .tab .label-name',status:'.statusbar-item .statusbar-item-label',
      editor:'.monaco-editor .view-line span span'
    }
    for(let n=0;n<26;n++){
      if(await read("!!document.querySelector('.explorer-item .label-name')&&!!document.querySelector('.monaco-editor .view-line span span')"))break
      await pause(500)
    }
    await pause(2800)
    if ((await read("document.body.innerText.includes('Continue without Signing In')"))) {
      for(const type of ['keyDown','keyUp']) await call('Input.dispatchKeyEvent',{type,key:'Escape',code:'Escape',windowsVirtualKeyCode:27})
    }
    await pause(11000)
    const samples=await read('('+function(sels){
      const result={}
      for(const [name,sel] of Object.entries(sels)){
        const e=[...document.querySelectorAll(sel)].find(v=>v.getBoundingClientRect().width && v.innerText.trim())
        if(!e)continue
        const style=getComputedStyle(e)
        result[name]=[style.fontFamily,style.fontSize,e.innerText.slice(0,35)]
      }
      return {result,title:document.title,excerpt:document.body.innerText.slice(-450)}
    }.toString()+')('+JSON.stringify(selectors)+')')
    console.log(samples)
    const shot=await call('Page.captureScreenshot',{format:'png'})
    if (shot) fs.writeFileSync(path.join(root,state+'.png'),Buffer.from(shot.data,'base64'))
    const icon=await read("getComputedStyle(document.querySelector('.menubar .toolbar-toggle-more'),'::before').fontFamily")
    console.log('overflow icon',icon)
    assert.match(icon,/codicon/i)
    const result=samples.result
    await call('DOM.enable')
    await call('CSS.enable')
    const doc=(await call('DOM.getDocument')).root
    for(const id of ['menu','side','tab','editor']) {
      const item=await call('DOM.querySelector',{nodeId:doc.nodeId,selector:selectors[id]})
      if(item.nodeId) {
        const rendered=await call('CSS.getPlatformFontsForNode',{nodeId:item.nodeId})
        console.log(id,rendered)
        if (state==='custom' && id!=='editor') assert.ok(rendered.fonts.some(x=>x.familyName===family || (family==='微软雅黑' && /Microsoft YaHei/.test(x.familyName))))
      }
    }
    for (const id of ['menu','side','tab','status']){
      assert.ok(result[id],id+' missing')
      if(state==='custom'){
        assert.ok(result[id][0].includes(family))
        assert.equal(result[id][1],'16px')
      } else {
        assert.doesNotMatch(result[id][0],/^"?Consolas/)
        assert.equal(result[id][1],id==='status'?'12px':'13px')
      }
    }
    assert.equal(result.editor[0], 'Consolas, "Courier New", monospace')
    assert.equal(result.editor[1],'14px')
    fs.writeFileSync(path.join(root,state+'.json'),JSON.stringify(samples,null,2))
  }finally{
    ws.send(JSON.stringify({id:++id,method:'Page.close'}))
    await pause(600)
    ws.close()
  }
}
work().catch(e=>{console.error(e); process.exitCode=1})
