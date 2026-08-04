import React, { useEffect, useState } from "react";
import { Modal, ModalBody } from "reactstrap";
import { connect } from "react-redux";
import classNames from "classnames";
import Draggable from "react-draggable";
import {
  useWindowSize,
  getDraggableBounds,
} from "../CustomHookForDraggable/useWindowSize";
import LoadingIcon from "mdi-react/LoadingIcon";

let dragFlag = true;
const DragableModal = (props) => {
  const spinner = React.useCallback(
    (type, component = props.secondComponentName || props.firstComponentName) =>
      props.spinnerActions.findIndex((f) => f === component + type),
    //eslint-disable-next-line
    [props.spinnerActions]
  );

  const [wWidth, wHeight] = useWindowSize();
  const [draggableBounds, setDraggableBounds] = useState({});
  const [dragPosition, setDragPosition] = useState(
    props.classHandle !== "handle" ? { x: 20, y: 20 } : { x: 0, y: 0 }
  );

  const toggleHandler = () => {
    props.toggle();
    setDragPosition(
      props.classHandle === "second-handle" ?
        { x: 20, y: 20 } : { x: 0, y: 0 }); // to reset the models position on close
  };

  useEffect(() => {
    dragFlag = true;
  }, [wWidth, wHeight]);

  const setBounds = () => {
    setDraggableBounds(getDraggableBounds(`.${props.classHandle}`));
    dragFlag = false;
  };

  const modalClass = classNames({
    "modal-dialog--colored": false,
    "modal-dialog--header": true,
  });

  return (
    <Draggable
      handle={`.${props.classHandle}`}
      onStop={(event, data) => {
        setDragPosition({ x: data.lastX, y: data.lastY });
      }}
      onStart={() => {
        if (dragFlag) {
          setBounds();
        }
      }}
      bounds={draggableBounds}
      position={dragPosition}
    >
      <Modal
        isOpen={props.modal}
        toggle={toggleHandler}
        modalClassName={`${props.rtl.direction}-support`}
        className={`modal-dialog--success ${modalClass}`}
        backdrop="static"
        keyboard
        scrollable={false}
        size={props.size}
        centered
        dir={props.rtl.direction}
      >
        <div className={`${props.classHandle} grabCursor modal__header`}>
          <button
            className="lnr lnr-cross modal__close-btn"
            type="button"
            onClick={() => {
              toggleHandler(false);
            }}
          />

          <div className="d-flex">
            <div>
              <h4 className="text-modal  modal__title modal-size">
                {props.headerTitle}
              </h4>
            </div>
            {spinner(
              props.secondSpinnerConstant || props.firstSpinnerConstant
            ) > -1 ? (
              <div className="modal_header_spinner pl-2">
                <LoadingIcon />
              </div>
            ) : (
              ""
            )}
          </div>
        </div>

        <ModalBody className="">
          <div>{props.children}</div>
        </ModalBody>
      </Modal>
    </Draggable>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl,
  spinnerActions: state.system.spinnerActions,
});

// mapping action and store the function via props
export default connect(mapStateToProps)(DragableModal);
