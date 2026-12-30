"""Build the Chinese title-font overlay from the privately supplied save-icon DAT3.

Usage: python build_title_ui_overlay.py --source-dat3 PATH --research-dir PATH --output-dir PATH
The proprietary input/output resources are deliberately excluded from source packages.
"""
import argparse,sys,struct,hashlib,json
from pathlib import Path

u=lambda b,p:struct.unpack_from('<I',b,p)[0]
sha=lambda b:hashlib.sha256(b).hexdigest()

def patch_popup_buttons(movie):
    """Give short PC labels a real minimum field width in the Chinese GPOP movie."""
    if sha(movie) != '65c1b616a1772a0f310e3f8215b110f35decb9fcf385a1effde80f74af34f7d8':
        raise ValueError('Unexpected title-font GPOP movie')
    result = bytearray(movie)
    chunks = {}
    offset = 8
    while offset < len(result):
        size = u(result, offset + 4)
        chunks[movie[offset:offset+4]] = memoryview(result)[offset+8:offset+size]
        offset += size
    actions, constants = chunks[b'itpa'], chunks[b'snoc']

    # createPCBtnInstance: keep a copy of txtF while supplying its path to
    # SetVar. This frees the repeated lookup for max(CurrStringWidth, 52).
    # Reuse its private register reference as an integer constant.
    const_table = u(constants, 28)
    width_ref = 0x7A08
    struct.pack_into('<II', constants, const_table + 8*u(actions, width_ref), 7, 52)
    actions[0x6251:0x6253] = bytes([0x4C, 0x96])  # duplicate, aligned push
    code = bytearray()
    def aligned(opcode, *words):
        code.append(opcode)
        code.extend(bytes(-(0x6276 + len(code)) % 4))
        code.extend(struct.pack('<%dI' % len(words), *words))

    aligned(0x96, 4, 0x7A18)  # "_width", "CurrStringWidth", 1, "GetVar"
    code.extend([0x3D, 0x4C])  # call, duplicate measured width
    code.extend([0x4C, 0x17])  # stack-neutral padding for the in-place edit
    aligned(0x96, 1, width_ref)
    code.append(0x67)  # greater
    aligned(0x9D, 0)  # jump to SetMember if the measured width is larger
    branch_end = len(code)
    code.append(0x17)  # drop undersized value
    aligned(0x96, 1, width_ref)
    struct.pack_into('<I', code, branch_end - 4, len(code) - branch_end)
    code.append(0x4F)  # set txtF._width before the game sizes fill_mc
    aligned(0x87, 2)  # restore register 2, then rejoin the original epilogue
    actions[0x6276:0x62AC] = code

    # createPCHelpText uses the same margin for the fill and the separation.
    # The anchor is local to this popup's bottom bracket (1280x720 stage).
    struct.pack_into('<I', constants, const_table + 8*u(actions, 0x7AA4) + 4, 16)
    struct.pack_into('<f', actions, 0x1850, 578.25)
    return bytes(result)

def patch_apx(data):
    chunks=[];o=8;changed=0
    while o<len(data):
        n=u(data,o+4)
        if n<8 or o+n>len(data):raise ValueError('Invalid APX chunk')
        tag=data[o:o+4]
        if tag!=b'gila':chunks.append([tag,data[o+8:o+n]])
        o+=n
    d=dict(chunks)
    if b'itpa' not in d or b'snoc' not in d:return data,0
    b=bytearray(d[b'itpa']);root=u(d[b'snoc'],20)
    if u(b,root)!=9:raise ValueError('Invalid APX root')
    count,table=struct.unpack_from('<II',b,root+20)
    if count>100000 or table+4*count>len(b):raise ValueError('Invalid APX table')
    for i in range(count):
        p=u(b,table+4*i)
        if not p or u(b,p)!=3:continue
        at=u(b,p+8)
        if b[at:at+14]!=b'RussellSquare\0':continue
        struct.pack_into('<I',b,p+8,len(b));b.extend(b'eurostileltstdbold32\0');changed+=1
    if not changed:return data,0
    for chunk in chunks:
        if chunk[0]==b'itpa':chunk[1]=bytes(b)
    out=bytearray(b'fxpa'+bytes(4))
    for tag,b in chunks:
        if (len(out)+8)%16:
            pad=(-(len(out)+8))%16
            if pad<8:pad+=16
            out+=b'gila'+struct.pack('<I',pad)+bytes(pad-8)
        out+=tag+struct.pack('<I',len(b)+8)+b
    struct.pack_into('<I',out,4,len(out));return bytes(out),changed

def main():
    p=argparse.ArgumentParser();p.add_argument('--source-dat3',type=Path,required=True);p.add_argument('--research-dir',type=Path,required=True);p.add_argument('--output-dir',type=Path,required=True);a=p.parse_args()
    if sha(a.source_dat3.read_bytes()) not in {
        '3e237c3d9650c39920881b6717939e47c75f0cacc99f60b1390b3769399e6db8',
        'adc7195c9a32a14fa8087f07d870d271e14aa039ba947db141d17fdebcaaf1b6',
    }:raise ValueError('Expected validated save-icon DAT3')
    sys.path.insert(0,str(a.research_dir));from ds2 import bigarchive,streamfile,streamwrite,toc
    with a.source_dat3.open('rb') as f:
        idx,_=bigarchive.read_index(f)
        def read(h):o,n=idx[h];f.seek(o);return f.read(n)
        original=read(0x15c7731f);table=read(0x16408156)
    _,assets=streamfile.read(original);w=streamwrite.Writer();total=0;changed=[]
    for asset in assets:
        if asset.type=='APX':b,n=patch_apx(asset.payload())
        else:n=0
        if n:
            if asset.name == 'gpoppopuphuman.apx':
                b = patch_popup_buttons(b)
            total+=len(b)-asset.usize;w.add_asset(asset,b);changed.append(asset.name)
        else:
            w._put(asset.header)
            for _,chunk in asset.chunks:w._put(chunk)
    stream=w.data();table=toc.set_size(table,'frontend\\frontend',sum(x.usize for x in assets)+total)
    if sha(stream)!='4327033c643c551b9a0850792c3137e0090b414d8615c3e148222906b1999cdd' or sha(table)!='29a17fc868d38d198aecdaf7759bca847dc967b822a7a564491f633a77023db2':raise ValueError('Output differs from verified role overlay')
    _,back=streamfile.read(stream)
    for before,after in zip(assets,back):
        if before.name not in changed:assert before.payload()==after.payload()
    a.output_dir.mkdir(parents=True,exist_ok=True)
    (a.output_dir/'Frontend.title.str').write_bytes(stream);(a.output_dir/'Frontend.title.toc').write_bytes(table)
    (a.output_dir/'title-font-manifest.json').write_text(json.dumps({'changed_movies':changed,'font':'eurostileltstdbold32','save_artwork_preserved':True,'stream_sha256':sha(stream),'toc_sha256':sha(table)},indent=2),encoding='utf-8')
    print('Verified',len(changed),'title movies; all other payloads preserved')
if __name__=='__main__':main()
